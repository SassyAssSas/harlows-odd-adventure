using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    public abstract class LabelValueView<T> : MonoBehaviour {
        [SerializeField]
        private TextMeshProUGUI _labelDisplay;
        protected TextMeshProUGUI LabelDisplay => _labelDisplay;

        [SerializeField]
        private TextMeshProUGUI _valueDisplay;
        protected TextMeshProUGUI ValueDisplay => _valueDisplay;

        public string Label {
            get => _labelDisplay.text;
            set => _labelDisplay.text = value;
        }

        private T _value;
        public T Value {
            get => _value;
            set {
                _value = value;

                UpdateValueDisplay(value, _valueDisplay);
            }
        }

        protected abstract void UpdateValueDisplay(T value, TextMeshProUGUI display);
    }
}
