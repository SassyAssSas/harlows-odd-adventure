using System.Linq;
using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "window-scale-setting", menuName = "Project/Settings/Window Scale")]
    public class WindowScaleSetting : Setting<int> {
        public override string GetValueString() {
            return Value.ToString();
        }

        public override void ToggleValue() {
            var highestNativeResolution = Screen.resolutions.Last();
            var resolutionsAmount = highestNativeResolution.height / 480;

            Value = Value + 1 <= resolutionsAmount ? Value + 1 : 1;
        }
    }
}
