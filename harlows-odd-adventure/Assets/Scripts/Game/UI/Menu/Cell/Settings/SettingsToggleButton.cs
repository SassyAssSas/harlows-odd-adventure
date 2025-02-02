using TMPro;
using UnityEngine;

namespace Violoncello.Bluename {
    public class SettingsToggleButton : TextButton {
        [SerializeField]
        private TextMeshProUGUI _valueDisplay;
        private bool _value;
        public bool Value { 
            get => _value;
            set {
                _value = value;

                _valueDisplay.text = value ? "ON" : "OFF"; 
            }
        }
    }
}
