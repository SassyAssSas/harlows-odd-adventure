using TMPro;
using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay {
    public class EquipmentStatDeltaView : LabelValueView<int> {
        [SerializeField]
        private Color _positiveColor;

        [SerializeField]
        private Color _neutralColor;

        [SerializeField]
        private Color _negativeColor;

        private int _delta;
        public int Delta {
            get => _delta;
            set {
                _delta = value;

                UpdateValueDisplay(Value, ValueDisplay);
            }
        }

        public void SetValueAndDelta(int value, int delta) {
            Value = value;
            Delta = delta;
        }

        protected override void UpdateValueDisplay(int value, TextMeshProUGUI display) {
            display.color = Delta switch {
                0 => _neutralColor,
                > 0 => _positiveColor,
                < 0 => _negativeColor
            };

            var deltaString = Delta > 0 ? $"(+{Delta})" : $"({Delta})";

            display.text = Delta != 0 ? $"{value} {deltaString}" : value.ToString();
        }
    }
}
