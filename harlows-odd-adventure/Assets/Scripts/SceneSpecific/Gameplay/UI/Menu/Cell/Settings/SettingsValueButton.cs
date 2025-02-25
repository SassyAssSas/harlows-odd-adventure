using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class SettingsValueButton : TextButton {
        [SerializeField]
        private TextMeshProUGUI _valueDisplay;
        public string Value {
            get => _valueDisplay.text;
            set => _valueDisplay.text = value;
        }

        public void SetTextAndValue(string text, string value) {
            Text = text;
            Value = value;
        }
    }
}
