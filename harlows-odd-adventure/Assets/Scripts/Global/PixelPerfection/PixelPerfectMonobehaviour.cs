using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow {
    public class PixelPerfectMonobehaviour : MonoBehaviour {
        [SerializeField]
        private float _pixelLength;
        protected float PixelLength => _pixelLength;

        private Vector3 rawLocalPosition;
        private Vector3 roundLocalPosition;

        private Vector3 rawPosition;
        private Vector3 roundPosition;

        public Vector2 RawLocalPosition {
            get => rawLocalPosition;
            set {
                var value3D = new Vector3(value.x, value.y, rawLocalPosition.z);

                rawLocalPosition = value3D;
                roundLocalPosition = value3D.RoundToNearestMultiple(PixelLength);

                transform.localPosition = roundLocalPosition;

                rawPosition = transform.position;
                roundPosition = transform.position.RoundToNearestMultiple(PixelLength);
            }
        }

        public Vector2 RawLocalPosition3D {
            get => rawLocalPosition;
            set {
                rawLocalPosition = value;
                roundLocalPosition = value.RoundToNearestMultiple(PixelLength);

                transform.localPosition = roundLocalPosition;

                rawPosition = transform.position;
                roundPosition = transform.position.RoundToNearestMultiple(PixelLength);
            }
        }

        public Vector2 RawPosition {
            get => rawPosition;
            set {
                var value3D = new Vector3(value.x, value.y, rawPosition.z);

                rawPosition = value3D;
                roundPosition = value3D.RoundToNearestMultiple(PixelLength);

                transform.position = roundPosition;

                rawLocalPosition = transform.localPosition;
                roundLocalPosition = transform.localPosition.RoundToNearestMultiple(PixelLength);
            }
        }

        public Vector3 RawPosition3D {
            get => rawPosition;
            set {
                rawPosition = value;

                rawPosition = value;
                roundPosition = value.RoundToNearestMultiple(PixelLength);

                transform.position = roundPosition;

                rawLocalPosition = transform.localPosition;
                roundLocalPosition = transform.localPosition.RoundToNearestMultiple(PixelLength);
            }
        }
        
        public float Rotation {
            get => transform.eulerAngles.z;
            set => transform.eulerAngles = transform.eulerAngles.But(z: value);
        }

        public Vector2 RoundPosition => roundPosition;
        public Vector2 RoundLocalPosition => roundLocalPosition;

        public Vector3 RoundPosition3D => roundPosition;
        public Vector3 RoundLocalPosition3D => roundLocalPosition;
        
        protected virtual void Awake() {
            if (_pixelLength == 0f) {
                Debug.LogWarning($"Pixel Length wasn't set. PixelPerfectMonoBehaviour will not affect the object.", gameObject);
            }

            SetRawPosition3D(transform.position);
        }

        public void SetRawPositionAndRotation(Vector2 position, float zEuler) {
            SetRawPositionAndRotation(position, Quaternion.Euler(0f, 0f, zEuler));
        }

        public void SetRawPositionAndRotation(Vector2 position, Quaternion rotation) {
            var position3D = new Vector3(position.x, position.y, rawPosition.z);

            rawPosition = position3D;
            roundPosition = position3D.RoundToNearestMultiple(PixelLength);

            rawLocalPosition = transform.localPosition;
            roundLocalPosition = transform.localPosition.RoundToNearestMultiple(PixelLength);

            transform.SetPositionAndRotation(roundPosition, rotation);
        }

        public void SetRawPositionAndRotation(Vector3 position, Quaternion rotation) {
            rawPosition = position;
            roundPosition = position.RoundToNearestMultiple(PixelLength);

            rawLocalPosition = transform.localPosition;
            roundLocalPosition = transform.localPosition.RoundToNearestMultiple(PixelLength);

            transform.SetPositionAndRotation(roundPosition, rotation);
        }

        public void SetRawPosition3D(Vector3 rawPosition) {
            this.rawPosition = rawPosition;

            roundPosition = _pixelLength <= 0
                ? rawPosition
                : rawPosition.RoundToNearestMultiple(_pixelLength);

            transform.position = roundPosition;
        }

        public void PixelPerfectMove(Vector3 movement) {
            SetRawPosition3D(RawPosition3D + movement);
        }

        public void PixelPerfectMove(Vector2Int pixelMovement, BoxCollider2D boxCollider, LayerMask collidersLayerMask) {
            var unitsMovement = (Vector2)pixelMovement * PixelLength;
            var targetPosition = (RoundPosition + unitsMovement).RoundToNearestMultiple(PixelLength);

            if (!Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask)) {
                SetRawPosition3D(targetPosition);
                return;
            }

            var horizontalMovement = unitsMovement.But(y: 0);
            targetPosition = (RoundPosition + horizontalMovement).RoundToNearestMultiple(PixelLength);

            if (!Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask)) {
                SetRawPosition3D(targetPosition);
                return;
            }

            var verticalMovement = unitsMovement.But(x: 0);
            targetPosition = (RoundPosition + verticalMovement).RoundToNearestMultiple(PixelLength);

            if (!Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask)) {
                SetRawPosition3D(targetPosition);
                return;
            }
        }

        public void PixelPerfectMove(Vector2 movement, BoxCollider2D boxCollider, LayerMask collidersLayerMask) {
            var targetPosition = (RawPosition + movement).RoundToNearestMultiple(_pixelLength);

            if (!Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask)) {
                RawPosition = RawPosition + movement;
                return;
            }

            var horizontalMovement = movement.But(y: 0f);
            targetPosition = (RawPosition + horizontalMovement).RoundToNearestMultiple(_pixelLength);

            if (!Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask)) {
                RawPosition = RawPosition + horizontalMovement;
                return;
            }

            var verticalMovement = movement.But(x: 0f);
            targetPosition = (RawPosition + verticalMovement).RoundToNearestMultiple(_pixelLength);

            if (!Physics2D.OverlapBox(targetPosition + boxCollider.offset, boxCollider.size, 0f, collidersLayerMask)) {
                RawPosition = RawPosition + verticalMovement;
            }
        }

        public void SetLocalScale(float scale) {
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        public void SetLocalScale(float x, float y) {
            transform.localScale = new Vector3(x, y, 1f);
        }

        public void SetRotationAngle(float zEuler) {
            transform.eulerAngles = new Vector3(0f, 0f, zEuler);
        }
    }
}
