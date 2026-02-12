using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(RectTransform))]
    public class BarDisplay : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        [SerializeField]
        private RectTransform _filling;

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
            var width = _rectTransform.rect.width * _fillingPercentage;

            _filling.sizeDelta = _filling.sizeDelta.But(x: width);
        }
    }
}
