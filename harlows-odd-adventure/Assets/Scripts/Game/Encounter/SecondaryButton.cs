using TMPro;
using UnityEngine;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class SecondaryButton : MonoBehaviour {
        private TextMeshProUGUI _tmp;

        public string Text { get; private set; }
        public bool Selected { get; private set; }

        public RectTransform RectTransform { get; private set; }

        private void Awake() {
            _tmp = GetComponent<TextMeshProUGUI>();
            RectTransform = GetComponent<RectTransform>();
        }

        public void SetSelected(bool value) {
            Selected = value;

            UpdateDisplayText();
        }

        public void SetText(string text) {
            Text = text;

            UpdateDisplayText();
        }

        private void UpdateDisplayText() {
            _tmp.text = Selected
                ? $"  {Text}"
                : $"* {Text}";
        }
    }
}
