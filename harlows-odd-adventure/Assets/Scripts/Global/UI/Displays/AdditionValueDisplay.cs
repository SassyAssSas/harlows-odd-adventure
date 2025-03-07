using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class AdditionValueDisplay : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private int _mainValue;
        public int MainValue {
            get => _mainValue;
            set {
                _mainValue = value;

                UpdateValuesDisplay();
            }
        }

        private int _addictiveValue;
        public int AddictiveValue {
            get => _addictiveValue;
            set {
                _addictiveValue = value;

                UpdateValuesDisplay();
            }
        }

        public void SetMainAndAdditionValues(int main, int additive) {
            _mainValue = main;
            _addictiveValue = additive;

            UpdateValuesDisplay();
        }


        private void UpdateValuesDisplay() {
            var additiveText = AddictiveValue > 0
                ? $"(+{AddictiveValue})"
                : string.Empty;

            TextMeshPro.text = $"{MainValue} {additiveText}";
        }
    }
}
