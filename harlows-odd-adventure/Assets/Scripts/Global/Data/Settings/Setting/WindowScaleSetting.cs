using UnityEngine;

namespace Violoncello.Harlow {
    [CreateAssetMenu(fileName = "window-scale-setting", menuName = "Project/Settings/Window Scale")]
    public class WindowScaleSetting : Setting<int> {
        public override string GetValueString() {
            return Value.ToString();
        }

        public override void ToggleValue() {
            var resolutionsAmount = Screen.currentResolution.height / 480;

            Value = Value + 1 <= resolutionsAmount ? Value + 1 : 1;
        }
    }
}
