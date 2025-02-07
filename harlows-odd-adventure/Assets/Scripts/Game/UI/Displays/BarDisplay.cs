using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform))]
    public class BarDisplay : MonoBehaviour {
        [SerializeField]
        private RectTransform _filling;

        private RectTransform _rectTransformBuffer;
        private RectTransform TextMeshPro => this.GetComponentBuffer(ref _rectTransformBuffer);

        [SerializeField]
        private float _fillingPercentage;
        /// <summary>
        /// Values between 0.0 and 1.0
        /// </summary>
        public float FillingPercentage {
            get => _fillingPercentage;
            set {
                _fillingPercentage = Mathf.Clamp01(value);

                var width = TextMeshPro.rect.width * value;

                _filling.sizeDelta = _filling.sizeDelta.But(x: width);
            }
        }
    }
}
