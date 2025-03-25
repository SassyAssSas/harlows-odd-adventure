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

        [SerializeField]
        private Color _defaultColor;

        [SerializeField]
        private Color _fullColor;

        [SerializeField]
        private bool _changeColorOnFull;

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, 100);

                _value = value;

                var text = value == 100 && _displayMaxOnFull
                    ? "MAX"
                    : $"{value}%";

                _textView.color = value == 100 && _changeColorOnFull
                    ? _fullColor
                    : _defaultColor;

                SetText(text);
            }
        }

        private void Reset() {
            _defaultColor = Color.white;
            _fullColor = new Color(1f, 1f, 0f, 1f);
        }

        private void SetText(string value) {
            _textView.text = value;
            _textShadowView.text = value;
        }
    }
}
