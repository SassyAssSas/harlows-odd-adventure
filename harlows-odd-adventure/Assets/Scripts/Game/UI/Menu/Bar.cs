using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    public class Bar : MonoBehaviour {
        [SerializeField]
        private RectTransform _filling;

        private RectTransform _rectTransform;

        private float _fillingPercentage;
        public float FillingPercentage {
            get => _fillingPercentage;
            set {
                var width = value * (_rectTransform.sizeDelta.x / 100);

                _filling.sizeDelta = _filling.sizeDelta.But(x: width);
            }
        }

        private void Awake() {
            _rectTransform = GetComponent<RectTransform>();
        }
    }
}
