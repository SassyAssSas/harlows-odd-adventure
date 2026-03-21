using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class Soul : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;
        protected SpriteRenderer SpriteRenderer => _spriteRenderer;

        [SerializeField, GetComponent]
        private BoxCollider2D _boxCollider;
        protected BoxCollider2D BoxCollider => _boxCollider;

        [SerializeField]
        private PixelPerfectMonobehaviour[] _afterimages;
        protected PixelPerfectMonobehaviour[] Afterimages => _afterimages;

        [SerializeField, GetComponentInChildren]
        private Graze _graze;

        [Header("Movement")]
        [SerializeField, Min(0f)]
        protected float _movementSpeed = 3f;

        [SerializeField, Min(0f)]
        protected float _preciseMovementSpeed = 1.5f;

        [Header("Dash")]
        [SerializeField, Min(0f)]
        protected float _dashMovementSpeed = 10f;

        [SerializeField, Min(0f)]
        protected double _dashCooldownTimeSeconds = 0.1f;

        [SerializeField, Min(0f)]
        protected double _dashMaxDistance = 2f;

        [SerializeField, Min(0f)]
        protected float _afterimagesMinMovementTimeSeconds = 0.05f;

        [SerializeField, Min(0f)]
        protected float _afterimagesMaxMovementTimeSeconds = 0.25f;

        [Header("Hitbox")]
        [SerializeField, Min(0f)]
        protected float _hitboxRadius = 0.175f;

        [Header("Invincibility")]
        [SerializeField, Min(0)]
        protected int _defaultInvincilityFrames = 5;

        [SerializeField, Min(0)]
        protected float _invincibilityFrameDurationSeconds = 0.2f;

        [Header("Colors")]
        [SerializeField]
        protected Color _defaultColor = new Color32(213, 53, 217, 255);

        [SerializeField]
        protected Color _darkColor = new Color32(143, 28, 147, 255);
        
        [Header("Debug")]
        [SerializeField]
        private bool _drawBulletSensitiveHitboxGizmos = false;

        private CancellationTokenSource cts;

        protected InputService input;

        public bool IsInvincible => isRecoveringFromHit || isDashing;

        private bool isRecoveringFromHit;
        private bool isDashing;
        private bool movedThisFrame;

        private float dashedDistance;
        private double previousDashEndTime;

        private Vector2 dashMovementDirection;

        private Vector2 previousCallPosition;

        private bool canDash;
        private bool increaseGrazeArea;
        private int extraInvincibilityFrames;

        protected abstract bool TryPayForDash();
        protected abstract bool GetCanDash();
        protected abstract bool GetIncreaseGrazeArea();
        protected abstract int GetExtraInvincibilityFrames();

        public void Initialize() {
            dashedDistance = 0f;
            dashMovementDirection = Vector2.zero;
            previousCallPosition = RawPosition;
            previousDashEndTime = float.NegativeInfinity;

            canDash = GetCanDash();
            increaseGrazeArea = GetIncreaseGrazeArea();
            extraInvincibilityFrames = GetExtraInvincibilityFrames();
        }

        protected override void Awake() {
            base.Awake();

            input = new();
            cts = new();
        }

        private void OnEnable() {
            input.Player.Enable();
        }

        private void OnDisable() {
            input.Player.Disable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();

            cts.Cancel();
            cts.Dispose();
        }

        public bool TryGetTouchingBullet(out Bullet bullet) {
            var hits = Physics2D.OverlapCircleAll(RoundPosition3D, _hitboxRadius, Layers.BulletLayerMask);

            if (hits.Length != 0) {
                foreach (var hit in hits) {
                    if (hit.TryGetComponent(out bullet)) {
                        var isValid = bullet.Type switch {
                            BulletType.Default => true,
                            BulletType.Orange => !movedThisFrame,
                            BulletType.Blue => movedThisFrame,
                            _ => throw new System.NotImplementedException($"Unhandled case: {bullet.Type}"),
                        };

                        if (isValid) {
                            return true;
                        }
                    }
                    else {
                        throw new MissingComponentException($"GameObject on Bullet layer is missing the Bullet component: {hit.name}");
                    }
                }
            }

            bullet = null;
            return false;
        }

        public bool TryDash() {
            if (isDashing || !canDash || previousDashEndTime + _dashCooldownTimeSeconds > Time.timeAsDouble) {
                return false;
            }

            var dash = input.Player.SPACE.WasPressedThisFrame() && TryPayForDash();

            if (dash) {
                isDashing = true;
                UpdateGrazeActivity();

                for (int i = 0; i < Afterimages.Length; i++) {
                    var timeSeconds = Mathf.Lerp(_afterimagesMinMovementTimeSeconds, _afterimagesMaxMovementTimeSeconds, (i + 1f) / Afterimages.Length);

                    Routine.Run(MoveAfterimageRoutine(Afterimages[i], timeSeconds, cts.Token));
                }

                return true;
            }

            return false;
        }

        public void Move() {
            var movementDirection = input.Player.Move.ReadValue<Vector2>();

            if (isDashing) {
                if (input.Player.SPACE.inProgress && dashedDistance < _dashMaxDistance) {
                    if (dashMovementDirection != movementDirection && movementDirection != Vector2.zero) {
                        dashMovementDirection = movementDirection;
                    }

                    var delta = Time.deltaTime * _dashMovementSpeed * dashMovementDirection;

                    dashedDistance += delta.magnitude;
                    PixelPerfectMove(delta, BoxCollider, Layers.WallLayerMask);
                }
                else {
                    isDashing = false;
                    dashedDistance = 0f;
                    previousDashEndTime = Time.time;
                    dashMovementDirection = Vector2.zero;
                    UpdateGrazeActivity();
                }
            }
            else if (movementDirection != Vector2.zero) {
                var movementSpeed = input.Player.X.inProgress
                    ? _preciseMovementSpeed
                    : _movementSpeed;

                PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, BoxCollider, Layers.WallLayerMask);
            }

            movedThisFrame = RawPosition != previousCallPosition;
            previousCallPosition = RawPosition;
        }

        public IEnumerator<Routine> InvincibilityRoutine(CancellationToken cancellationToken) {
            isRecoveringFromHit = true;
            UpdateGrazeActivity();

            var isDarkened = false;

            var totalInvincibilityFramesAmount = _defaultInvincilityFrames + extraInvincibilityFrames;

            if (_invincibilityFrameDurationSeconds == 0f) {
                Debug.LogWarning("Invincibility frame duration was 0.");
                yield break;
            }

            for (int i = 0; i < totalInvincibilityFramesAmount; i++) {
                isDarkened = !isDarkened;

                SpriteRenderer.color = isDarkened
                    ? _darkColor
                    : _defaultColor;

                yield return Routine.WaitForSeconds(_invincibilityFrameDurationSeconds);
            }

            SpriteRenderer.color = _defaultColor;

            isRecoveringFromHit = false;
            UpdateGrazeActivity();
        }

        private IEnumerator<Routine> MoveAfterimageRoutine(PixelPerfectMonobehaviour afterimage, float timeSeconds, CancellationToken cancellationToken) {
            afterimage.gameObject.SetActive(true);

            var startPosition = RawPosition;

            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                afterimage.RawPosition = Vector2.Lerp(startPosition, RawPosition, t);
            });

            afterimage.gameObject.SetActive(false);
        }

        private void UpdateGrazeActivity() {
            _graze.IsEnabled = !isRecoveringFromHit && !isDashing;
        }

        public void OnDrawGizmos() {
            if (_drawBulletSensitiveHitboxGizmos) {
                Gizmos.color = Color.yellow;
                GizmosEx.DrawWireCircle(transform.position, _hitboxRadius);
            }
        }
    }
}
