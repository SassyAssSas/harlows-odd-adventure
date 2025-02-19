using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    public class PixelPerfectMonobehaviour : MonoBehaviour {
        [SerializeField]
        private float _pixelLength;

        private Vector3 _rawPosition;
        private Vector3 _position;

        public Vector3 RawPosition => _rawPosition;
        public Vector3 RoundPosition => _position;

        protected virtual void Awake() {
            if (_pixelLength == 0f) {
                Debug.LogWarning($"Pixel Length wasn't set. PixelPerfectMonoBehaviour will not affect the object.", gameObject);
            }

            SetRawPosition(transform.position);
        }

        public void SetRawPosition(Vector3 rawPosition) {
            _rawPosition = rawPosition;

            _position = _pixelLength <= 0
                ? rawPosition
                : rawPosition.RoundToNearestMultiple(_pixelLength);

            transform.position = _position;
        }

        public void PixelPerfectMove(Vector3 movement) {
            SetRawPosition(RawPosition + movement);
        }

        public void PixelPerfectMove(Vector3 movement, BoxCollider2D boxCollider, LayerMask collidersLayerMask) {
            var targetPosition = (Vector2)(_rawPosition + movement).RoundToNearestMultiple(_pixelLength);
            var hit = Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask);
            
            if (!hit) {
                SetRawPosition(RawPosition + movement);
                return;
            }

            var horizontalMovement = movement.But(y: 0f);

            targetPosition = (Vector2)(_rawPosition + horizontalMovement).RoundToNearestMultiple(_pixelLength);
            hit = Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask);

            if (!hit) {
                SetRawPosition(RawPosition + horizontalMovement);
                return;
            }

            var verticalMovement = movement.But(x: 0f);

            targetPosition = (Vector2)(_rawPosition + verticalMovement).RoundToNearestMultiple(_pixelLength);
            hit = Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask);

            if (!hit) {
                SetRawPosition(RawPosition + verticalMovement);
            }
        }
    }
}
