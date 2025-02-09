using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    public class PixelPerfectMonobehaviour : MonoBehaviour {
        private Vector3 _rawPosition;
        private Vector3 _position;

        public Vector3 RawPosition {
            get => _rawPosition;
            set {
                _rawPosition = value;
                _position = value.RoundToNearestMultiple(Constants.FullResolutionPixelLength);

                transform.position = _position;
            }
        }

        public Vector3 RoundPosition => _position;

        protected virtual void Awake() {
            RawPosition = transform.position;
        }

        private void OnValidate() {
           // Position = _position;
        }

        public void PixelPerfectMove(Vector3 movement) {
            RawPosition += movement;
        }

        public void PixelPerfectMove(Vector3 movement, Vector2 colliderSize, LayerMask collidersLayerMask, float pixelLength) {
            var targetPosition = (_rawPosition + movement).RoundToNearestMultiple(pixelLength);
            var hit = Physics2D.OverlapBox(targetPosition, colliderSize, 0f, collidersLayerMask);
            
            if (!hit) {
                RawPosition += movement;
                return;
            }

            var horizontalMovement = movement.But(y: 0f);

            targetPosition = (_rawPosition + horizontalMovement).RoundToNearestMultiple(pixelLength);
            hit = Physics2D.OverlapBox(targetPosition, colliderSize, 0f, collidersLayerMask);

            if (!hit) {
                RawPosition += horizontalMovement;
                return;
            }

            var verticalMovement = movement.But(x: 0f);

            targetPosition = (_rawPosition + verticalMovement).RoundToNearestMultiple(pixelLength);
            hit = Physics2D.OverlapBox(targetPosition, colliderSize, 0f, collidersLayerMask);

            if (!hit) {
                RawPosition += verticalMovement;
            }
        }
    }
}
