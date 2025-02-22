using UnityEngine;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Canvas))]
    public class PixelPerfectCanvasView : MonoBehaviour {
        private Canvas _canvasBuffer;
        private Canvas Canvas => this.GetComponentBuffer(ref _canvasBuffer);

        private SettingsModel _settingsModel;

        [Inject]
        public void Construct(SettingsModel settingsModel) {
            _settingsModel = settingsModel;
        }

        private void Awake() {
            OnWindowScaleChanged(_settingsModel.WindowScale.Value);    

            _settingsModel.WindowScale.OnValueChanged += OnWindowScaleChanged;
            _settingsModel.Fullscreen.OnValueChanged += OnFullscreenModeChanged;
        }

        private void OnDestroy() {
            _settingsModel.WindowScale.OnValueChanged -= OnWindowScaleChanged;
            _settingsModel.Fullscreen.OnValueChanged -= OnFullscreenModeChanged;
        }

        private void OnFullscreenModeChanged(bool inFullscreen) {
            if (inFullscreen) {
                Canvas.scaleFactor = Screen.currentResolution.height / 480f;
            }
            else {
                Canvas.scaleFactor = _settingsModel.WindowScale.Value;
            }
        }

        private void OnWindowScaleChanged(int value) {
            if (_settingsModel.Fullscreen.Value) {
                return;
            }

            Canvas.scaleFactor = value;
        }
    }
}
