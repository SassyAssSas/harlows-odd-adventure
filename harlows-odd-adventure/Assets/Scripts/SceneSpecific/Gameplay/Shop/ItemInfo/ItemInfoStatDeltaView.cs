using TMPro;

namespace Violoncello.Harlow {
    public class ItemInfoStatDeltaView : LabelValueView<int> {
        protected override void UpdateValueDisplay(int value, TextMeshProUGUI display) {
            display.text = $"+{value}";
        }
    }
}
