using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    public class LabelTwoValuesButton : TextButton {
        [SerializeField]
        private TextMeshProUGUI _firstValueDisplay;
        public string FirstValue {
            get => _firstValueDisplay.text;
            set => _firstValueDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _secondValueDisplay;
        public string SecondValue {
            get => _secondValueDisplay.text;
            set => _secondValueDisplay.text = value;
        }

        public void SetTextAndValues(string text, string firstValue, string secondValue) {
            Text = text;
            FirstValue = firstValue;
            SecondValue = secondValue;
        }
    }
}
