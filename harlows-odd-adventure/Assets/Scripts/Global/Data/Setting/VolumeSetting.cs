using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "volume-setting", menuName = "Project/Settings/Volume")]
    public class VolumeSetting : Setting<int> {
        public override string GetValueString() {
            return $"{Value}%";
        }

        public override void ToggleValue() {
            Value = Value <= 9 ? 100 : Value - 10;
        }
    }
}
