using TMPro;
using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Shop {
    public class ItemInfoStatDeltaView : LabelValueView<int> {
        [SerializeField]
        private Color _positiveColor;

        [SerializeField]
        private Color _neutralColor;

        [SerializeField]
        private Color _negativeColor;

        protected override void UpdateValueDisplay(int value, TextMeshProUGUI display) {
            display.color = value switch {
                0   => _neutralColor,
                > 0 => _positiveColor,
                < 0 => _negativeColor
            };

            display.text = value >= 0 ? $"+{value}" : value.ToString();
        }
    }
}
