using TMPro;
using UnityEngine;

namespace Violoncello.Bluename {
    public class SettingsPercentageButton : TextButton {
        [SerializeField]
        private TextMeshProUGUI _valueDisplay;
        private int _value;
        public int Value {
            get => _value;
            set {
                _value = value;

                _valueDisplay.text = $"{value}%";
            }
        }
    }
}
