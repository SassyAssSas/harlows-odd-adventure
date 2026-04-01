using UnityEngine;

namespace Violoncello.Harlow {
    [CreateAssetMenu(fileName = "fps-mode-setting", menuName = "Project/Settings/FPS Mode")]
    public class FPSModeSetting : Setting<FPSMode> {
        public override string GetValueString() {
            return Value switch {
                FPSMode.CLASSIC => "CLASSIC",
                FPSMode.SMOOTH => "SMOOTH",
                _ => throw new System.NotImplementedException($"Unhandled case: {Value}")
            };
        }

        public override void ToggleValue() {
            Value = Value switch {
                FPSMode.CLASSIC => FPSMode.SMOOTH,
                FPSMode.SMOOTH => FPSMode.CLASSIC,
                _ => throw new System.NotImplementedException($"Unhandled case: {Value}")
            };
        }
    }
}
