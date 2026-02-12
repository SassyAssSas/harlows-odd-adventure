using UnityEngine;
using Zenject;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(Canvas))]
    public class PixelPerfectCanvasView : MonoBehaviour {
        [SerializeField, GetComponent]
        private Canvas _canvas;

        private SettingsModel _settingsModel;

        [Inject]
        public void Construct(SettingsModel settingsModel) {
            _settingsModel = settingsModel;
        }

        private void Awake() {
            OnWindowScaleChanged(_settingsModel.WindowScale.Value);    

            _settingsModel.WindowScale.ValueChanged += OnWindowScaleChanged;
            _settingsModel.Fullscreen.ValueChanged += OnFullscreenModeChanged;
        }

        private void OnDestroy() {
            _settingsModel.WindowScale.ValueChanged -= OnWindowScaleChanged;
            _settingsModel.Fullscreen.ValueChanged -= OnFullscreenModeChanged;
        }

        private void OnFullscreenModeChanged(bool inFullscreen) {
            if (inFullscreen) {
                _canvas.scaleFactor = Screen.currentResolution.height / 480f;
            }
            else {
                _canvas.scaleFactor = _settingsModel.WindowScale.Value;
            }
        }

        private void OnWindowScaleChanged(int value) {
            if (_settingsModel.Fullscreen.Value) {
                return;
            }

            _canvas.scaleFactor = value;
        }
    }
}
