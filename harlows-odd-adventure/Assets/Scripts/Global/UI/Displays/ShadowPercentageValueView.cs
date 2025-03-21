using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    public class ShadowPercentageValueView : MonoBehaviour {
        [SerializeField]
        private TextMeshProUGUI _textView;

        [SerializeField]
        private TextMeshProUGUI _textShadowView;

        [SerializeField]
        private bool _displayMaxOnFull;

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, 100);

                _value = value;

                var text = value == 100 && _displayMaxOnFull
                    ? "MAX"
                    : $"{value}%";

                SetText(text);
            }
        }

        private void SetText(string value) {
            _textView.text = value;
            _textShadowView.text = value;
        }
    }
}
