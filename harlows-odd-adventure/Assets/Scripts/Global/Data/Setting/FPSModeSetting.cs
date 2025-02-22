using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "fps-mode-setting", menuName = "Project/Settings/FPS Mode")]
    public class FPSModeSetting : Setting<FPSMode> {
        public override string GetValueString() {
            return Value switch {
                FPSMode.Classic => "CLASSIC",
                FPSMode.VSync => "V-SYNC",
                _ => throw new System.NotImplementedException($"Unhandled case: {Value}")
            };
        }

        public override void ToggleValue() {
            Value = Value switch {
                FPSMode.Classic => FPSMode.VSync,
                FPSMode.VSync => FPSMode.Classic,
                _ => throw new System.NotImplementedException($"Unhandled case: {Value}")
            };
        }
    }
}
