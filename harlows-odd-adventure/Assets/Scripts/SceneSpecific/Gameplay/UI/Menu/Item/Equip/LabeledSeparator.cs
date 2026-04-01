using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    public class LabeledSeparator : MonoBehaviour {
        [SerializeField]
        private TextMeshProUGUI _label;

        [SerializeField]
        private Image _labelBackground;

        [SerializeField]
        private State[] _states;

        public void SetLabelAndBackgroundWidth(string label, float backgroundWidth) {
            _label.text = label;
            _labelBackground.rectTransform.sizeDelta = _labelBackground.rectTransform.sizeDelta.But(x: backgroundWidth);
        }

        public void SetState(int id) {
            _label.text = _states[id].Text;
            _labelBackground.rectTransform.sizeDelta = _labelBackground.rectTransform.sizeDelta.But(x: _states[id].BackgroundWidth);
        }

        public void HideLabel() {
            _label.gameObject.SetActive(false);
            _labelBackground.gameObject.SetActive(false);
        }

        public void ShowLabel() {
            _label.gameObject.SetActive(true);
            _labelBackground.gameObject.SetActive(true);
        }

        [Serializable]
        public class State {
            [field: SerializeField]
            public string Text { get; set; }

            [field: SerializeField]
            public float BackgroundWidth { get; set; }
        }
    }
}
