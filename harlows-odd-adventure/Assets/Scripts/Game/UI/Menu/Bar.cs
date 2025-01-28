using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform))]
    public class Bar : MonoBehaviour {
        [SerializeField]
        private RectTransform _filling;

        private RectTransform _rectTransform;

        private float _fillingPercentage;
        /// <summary>
        /// Values between 0.0 and 1.0
        /// </summary>
        public float FillingPercentage {
            get => _fillingPercentage;
            set {
                value = Mathf.Clamp01(value);

                var width = _rectTransform.rect.width * value;

                _filling.sizeDelta = _filling.sizeDelta.But(x: width);
            }
        }

        private void Awake() {
            _rectTransform = GetComponent<RectTransform>();
        }
    }
}
