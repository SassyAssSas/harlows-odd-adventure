using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "auto-run-setting", menuName = "Project/Settings/Auto-Run")]
    public class BooleanSetting : Setting<bool> {
        public override string GetValueString() {
            return Value ? "ON" : "OFF";
        }

        public override void ToggleValue() {
            Value = !Value;
        }
    }
}
