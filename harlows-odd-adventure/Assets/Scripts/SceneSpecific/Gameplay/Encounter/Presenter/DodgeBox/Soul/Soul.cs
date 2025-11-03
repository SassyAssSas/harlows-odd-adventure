using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class Soul : PixelPerfectMonobehaviour {
        [SerializeField]
        private float _movementSpeed;

        [SerializeField]
        private float _preciseMovementSpeed;

        [SerializeField]
        private float _hitboxRadius;

        [SerializeField]
        private int _invincibilityFrames;

        [SerializeField, Min(0)]
        private float _invincibilityFrameDurationSeconds;

        [SerializeField]
        private Color _defaultColor = new Color32(213, 53, 217, 255);

        [SerializeField]
        private Color _darkColor = new Color32(143, 28, 147, 255);

        private SpriteRenderer _spriteRendererBuffer;
        private SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _spriteRendererBuffer);

        private BoxCollider2D _boxColliderBuffer;
        private BoxCollider2D BoxCollider => this.GetComponentBuffer(ref _boxColliderBuffer);

        private InputService input;

        public bool IsInvincible { get; private set; }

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

        public bool TryGetTouchingBullet(out Bullet bullet) {
            var hit = Physics2D.OverlapCircle(RoundPosition3D, _hitboxRadius, Layers.BulletLayerMask);

            if (hit) {
                if (hit.TryGetComponent(out bullet)) {
                    return true;
                }
                else {
                    throw new MissingComponentException($"GameObject on Bullet layer is missing the Bullet component: {hit.name}");
                }
            }

            bullet = null;
            return false;
        }

        public void Move() {
            var movementDirection = input.Player.Move.ReadValue<Vector2>();
            
            var movementSpeed = input.Player.X.inProgress
                ? _preciseMovementSpeed
                : _movementSpeed;

            PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, BoxCollider, Layers.WallLayerMask);
        }

        public IEnumerator<Routine> InvincibilityRoutine(CancellationToken cancellationToken) {
            IsInvincible = true;

            var isDarkened = false;

            var totalInvincibilityFramesAmount = _invincibilityFrames + _sessionModel.PartyMembers.Where(m => m.Boost != null)
                                                                                                  .Select(m => m.Boost.ExtraInvincibilityFrames)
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

            IsInvincible = false;
        }
    }
}
