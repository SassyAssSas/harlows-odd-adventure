using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class DefaultSoul : Soul {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;
        protected SpriteRenderer SpriteRenderer => _spriteRenderer;

        [SerializeField, GetComponent]
        private BoxCollider2D _boxCollider;
        protected BoxCollider2D BoxCollider => _boxCollider;

        [SerializeField, GetComponentInChildren]
        private DefaultGraze _graze;

        [SerializeField]
        protected float _movementSpeed;

        [SerializeField]
        protected float _preciseMovementSpeed;

        [SerializeField]
        protected float _hitboxRadius;

        [SerializeField]
        protected int _invincibilityFrames;

        [SerializeField, Min(0)]
        protected float _invincibilityFrameDurationSeconds;

        [SerializeField]
        protected Color _defaultColor = new Color32(213, 53, 217, 255);

        [SerializeField]
        protected Color _darkColor = new Color32(143, 28, 147, 255);

        [Header("Debug")]
        [SerializeField]
        private bool _drawBulletSensitiveHitboxGizmos = true;

        private bool movedThisFrame;

        protected InputService input;

        public override bool IsInvincible { get; protected set; }

        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        protected override void Awake() {
            base.Awake();

            input = new();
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
        }

        public override bool TryGetTouchingBullet(out Bullet bullet) {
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

        public override void Move() {
            var movementDirection = input.Player.Move.ReadValue<Vector2>();

            if (movementDirection != Vector2.zero) {
                movedThisFrame = true;

                var movementSpeed = input.Player.X.inProgress
                  ? _preciseMovementSpeed
                  : _movementSpeed;

                PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, BoxCollider, Layers.WallLayerMask);
            }
            else {
                movedThisFrame = false;
            }
        }

        public override IEnumerator<Routine> InvincibilityRoutine(CancellationToken cancellationToken) {
            IsInvincible = true;
            _graze.IsEnabled = false;

            var isDarkened = false;

            var totalInvincibilityFramesAmount = _invincibilityFrames + _sessionModel.PartyMembers.Select(m => m.BoostSlot.TryGetEquipment(out BoostItem boost) ? boost.ExtraInvincibilityFrames : 0)
                                                                                                  .Sum();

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

            _graze.IsEnabled = true;
            IsInvincible = false;
        }

        public void OnDrawGizmos() {
            if (_drawBulletSensitiveHitboxGizmos) {
                Gizmos.color = Color.yellow;
                GizmosEx.DrawWireCircle(transform.position, _hitboxRadius);
            }
        }
    }
}
