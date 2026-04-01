using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    public class LabelValueButton : TextButton {
        [SerializeField]
        private TextMeshProUGUI _valueDisplay;
        public string Value {
            get => _valueDisplay.text;
            set => _valueDisplay.text = value;
        }

        public Vector2 GetValueDisplayPreferredSize(string value) {
            return _valueDisplay.GetPreferredValues(value);
        }

        public void SetTextAndValue(string text, string value) {
            Text = text;
            Value = value;
        }
    }
}
