using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Bluename.Encounters {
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

        private SpriteRenderer _spriteRendererBuffer;
        private SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _spriteRendererBuffer);


        private BoxCollider2D _boxColliderBuffer;
        private BoxCollider2D BoxCollider => this.GetComponentBuffer(ref _boxColliderBuffer);

        private InputService input;

        public bool IsInvincible { get; private set; }

        private Vector2 boxHitboxSize;

        protected override void Awake() {
            base.Awake();

            input = new();

            boxHitboxSize = new Vector2(_hitboxRadius * 2, _hitboxRadius * 2);
        }

        private void OnEnable() {
            input.Enable();
        }

        private void OnDisable() {
            input.Disable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public bool TryGetTouchingBullet(out Bullet bullet) {
            var hit = Physics2D.OverlapCircle(RoundPosition, _hitboxRadius, Layers.BulletLayerMask);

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
            var movementDirection = new Vector3();

            if (input.Player.MoveUp.inProgress) { // I was lazy to add a new input action just for this
                movementDirection.y++;
            }

            if (input.Player.MoveDown.inProgress) {
                movementDirection.y--;
            }

            if (input.Player.MoveLeft.inProgress) {
                movementDirection.x--;
            }

            if (input.Player.MoveRight.inProgress) {
                movementDirection.x++;
            }

            var movementSpeed = input.Player.X.inProgress
                ? _preciseMovementSpeed
                : _movementSpeed;

            PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, BoxCollider, Layers.WallLayerMask, Constants.FullResolutionPixelLength);
        }

        public IEnumerator<Routine> InvincibilityRoutine(CancellationToken cancellationToken) {
            IsInvincible = true;

            var defaultColor = SpriteRenderer.color;
            var darkenedColor = SpriteRenderer.color.But(a: 0.68f);

            var isDarkened = false;

            if (_invincibilityFrameDurationSeconds == 0f) {
                Debug.LogWarning("Invincibility frame duration was 0.");
                yield break;
            }

            for (int i = 0; i < _invincibilityFrames; i++) {
                isDarkened = !isDarkened;

                SpriteRenderer.color = isDarkened
                    ? darkenedColor
                    : defaultColor;

                yield return Routine.WaitForSeconds(_invincibilityFrameDurationSeconds);
            }

            SpriteRenderer.color = defaultColor;

            IsInvincible = false;
        }
    }
}
