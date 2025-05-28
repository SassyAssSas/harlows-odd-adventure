using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(RectTransform))]
    public class PixelPerfectRectTransform : MonoBehaviour {
        [SerializeField]
        private float _pixelLength;

        private Vector2 _rawPosition;
        private Vector2 _position;

        public Vector2 RawAnchoredPosition {
            get => _rawPosition;
            set {
                _rawPosition = value;

                _position = _pixelLength <= 0
                    ? value
                    : value.RoundToNearestMultiple(_pixelLength);

                RectTransform.anchoredPosition = _position;
            }
        }

        public Vector2 RoundAnchoredPosition => _position;

        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        protected virtual void Awake() {
            if (_pixelLength == 0f) {
                Debug.LogWarning($"Pixel Length wasn't set. PixelPerfectRectTransform will not affect the object.", gameObject);
            }

            SetRawAnchoredPosition(RectTransform.anchoredPosition);
        }

        public void SetRawAnchoredPosition(Vector3 rawPosition) {
            _rawPosition = rawPosition;

            _position = _pixelLength <= 0
                ? rawPosition
                : rawPosition.RoundToNearestMultiple(_pixelLength);

            RectTransform.anchoredPosition = _position;
        }

        public void PixelPerfectMove(Vector2 movement) {
            SetRawAnchoredPosition(RawAnchoredPosition + movement);
        }
    }
}
