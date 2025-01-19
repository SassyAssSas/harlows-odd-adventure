using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    public class PixelPerfectMonobehaviour : MonoBehaviour {
        public Vector3 Position {
            get => _position;
            set {
                _position = value;
                transform.position = _position.RoundToNearestMultiple(Constants.PixelWorldLength);
            }
        }

        private Vector3 _position;

        protected virtual void Awake() {
            Position = transform.position;
        }

        public void PixelPerfectMove(Vector3 movement) {
            Position += movement;
        }

        public void PixelPerfectMove(Vector3 movement, Vector2 colliderSize, LayerMask collidersLayerMask) {
            var targetPosition = (_position + movement).RoundToNearestMultiple(Constants.PixelWorldLength);
            var hit = Physics2D.OverlapBox(targetPosition, colliderSize, 0f, collidersLayerMask);

            if (!hit) {
                Position += movement;
                return;
            }

            var horizontalMovement = movement.But(y: 0f);

            targetPosition = (_position + horizontalMovement).RoundToNearestMultiple(Constants.PixelWorldLength);
            hit = Physics2D.OverlapBox(targetPosition, colliderSize, 0f, collidersLayerMask);

            if (!hit) {
                Position += horizontalMovement;
                return;
            }

            var verticalMovement = movement.But(x: 0f);

            targetPosition = (_position + verticalMovement).RoundToNearestMultiple(Constants.PixelWorldLength);
            hit = Physics2D.OverlapBox(targetPosition, colliderSize, 0f, collidersLayerMask);

            if (!hit) {
                Position += verticalMovement;
            }
        }
    }
}
