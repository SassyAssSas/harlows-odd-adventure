using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Violoncello.Harlow {
    public class ApplicationWindowManager : IDisposable {
        private SettingsModel _settingsModel;

        private InputService input;

        public ApplicationWindowManager(SettingsModel settingsModel) {
            _settingsModel = settingsModel;

            OnSettingsWindowScaleChanged(_settingsModel.WindowScale.Value);
            OnSettingsFPSModeChanged(_settingsModel.FpsModeSetting.Value);

            _settingsModel.Fullscreen.OnValueChanged += OnSettingsFullscreenChanged;
            _settingsModel.WindowScale.OnValueChanged += OnSettingsWindowScaleChanged;
            _settingsModel.FpsModeSetting.OnValueChanged += OnSettingsFPSModeChanged;

            input = new();
            input.Enable();

            input.Player.FullscreenToggle.started += OnFullScreenToggleInputStarted;
            input.Player.WindowScaleToggle.started += OnWindowScaleToggleInputStarted;
        }

        public void Dispose() {
            input.Disable();
            input.Dispose();

            input.Player.FullscreenToggle.started -= OnFullScreenToggleInputStarted;
            input.Player.WindowScaleToggle.started -= OnWindowScaleToggleInputStarted;

            _settingsModel.Fullscreen.OnValueChanged -= OnSettingsFullscreenChanged;
            _settingsModel.WindowScale.OnValueChanged -= OnSettingsWindowScaleChanged;
            _settingsModel.FpsModeSetting.OnValueChanged -= OnSettingsFPSModeChanged;
        }

        public void SetFullScreenMode(bool value) {
            OnSettingsFullscreenChanged(value);
        }

        public void SetWindowScale(int value) {
            OnSettingsWindowScaleChanged(value);
        }
        
        public void SetFPSMode(FPSMode fpsMode) {
            OnSettingsFPSModeChanged(fpsMode);
        }

        private void OnWindowScaleToggleInputStarted(InputAction.CallbackContext context) {
            _settingsModel.WindowScale.ToggleValue();
        }

        private void OnFullScreenToggleInputStarted(InputAction.CallbackContext context) {
            _settingsModel.Fullscreen.ToggleValue();
        }

        private void OnSettingsFullscreenChanged(bool value) {
            if (value) {
                var nativeResolution = Screen.resolutions.Last();
                var width = Mathf.RoundToInt(nativeResolution.height / 3 * 4);

                Screen.SetResolution(width, nativeResolution.height, UnityEngine.FullScreenMode.FullScreenWindow);
            }
            else {
                var resolution = new Vector2Int(640, 480) * _settingsModel.WindowScale.Value;

                Screen.SetResolution(resolution.x, resolution.y, false);
            }
        }

        private void OnSettingsWindowScaleChanged(int windowScale) {
            if (_settingsModel.Fullscreen.Value) {
                return;
            }

            var resolution = new Vector2Int(640, 480) * _settingsModel.WindowScale.Value;

            Screen.SetResolution(resolution.x, resolution.y, false);
        }

        private void OnSettingsFPSModeChanged(FPSMode fpsMode) {
            switch (fpsMode) {
                case FPSMode.CLASSIC:
                    Time.fixedDeltaTime = 1f / 30f;
                    Application.targetFrameRate = 30;
                    QualitySettings.vSyncCount = 0;
                    break;
                case FPSMode.SMOOTH:
                    Time.fixedDeltaTime = 1f / 120f;
                    Application.targetFrameRate = -1;
                    QualitySettings.vSyncCount = 1;
                    break;
                default:
                    throw new NotImplementedException($"Unahndled FPS mode case: {fpsMode}");
            }
        }
    }
}
