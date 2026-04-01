using UnityEngine;
using TMPro;

namespace Violoncello.Harlow.Global.UI {
    public class TensionPointsValueView : MonoBehaviour {
        [SerializeField, GetComponent]
        private TextMeshProUGUI _textView;

        [SerializeField]
        private Color _defaultColor;

        [SerializeField]
        private Color _fullColor;

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, 100);

                _value = value;

                var text = value == 100
                    ? "MAX"
                    : $"{value}%";

                _textView.color = value == 100
                    ? _fullColor
                    : _defaultColor;

                _textView.text = text;
            }
        }

        private void Reset() {
            _defaultColor = Color.white;
            _fullColor = new Color(1f, 1f, 0f, 1f);
        }
    }
}
