using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(RectTransform))]
    public class BarDisplay : MonoBehaviour {
        [SerializeField]
        private RectTransform _filling;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        [SerializeField]
        private float _fillingPercentage;
        /// <summary>
        /// Values between 0.0 and 1.0
        /// </summary>
        public float FillingPercentage {
            get => _fillingPercentage;
            set {
                _fillingPercentage = Mathf.Clamp01(value);

                UpdateFilling();
            }
        }

        public void UpdateFilling() {
            var width = RectTransform.rect.width * _fillingPercentage;

            _filling.sizeDelta = _filling.sizeDelta.But(x: width);
        }
    }
}
