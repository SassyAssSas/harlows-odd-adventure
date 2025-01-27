using TMPro;
using UnityEngine;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class PercentageValueDisplay : MonoBehaviour {
        private TextMeshProUGUI _tmp;

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, 100);

                _value = value;

                _tmp.text = $"{value}%";
            }
        }

        private void Awake() {
            _tmp = GetComponent<TextMeshProUGUI>();
        }
    }
}
