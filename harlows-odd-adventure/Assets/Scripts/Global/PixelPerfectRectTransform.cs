using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(RectTransform))]
    public class PixelPerfectRectTransform : MonoBehaviour {
        [SerializeField]
        private float _pixelLength;

        private Vector3 _rawPosition;
        private Vector3 _position;

        public Vector3 RawAnchoredPosition => _rawPosition;
        public Vector3 RoundAnchoredPosition => _position;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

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

        public void PixelPerfectMove(Vector3 movement) {
            SetRawAnchoredPosition(RawAnchoredPosition + movement);
        }
    }
}
