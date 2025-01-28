using TMPro;
using UnityEngine;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class SlashValueDisplay : MonoBehaviour {
        private TextMeshProUGUI _tmp;

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, _maxValue);

                _value = value;

                _tmp.text = $"{_value}/{_maxValue}";
            }
        }

        private int _maxValue;
        public int MaxValue {
            get => _maxValue;
            set {
                _maxValue = value;
                _value = Mathf.Clamp(value, 0, _maxValue);

                _tmp.text = $"{_value}/{_maxValue}";
            }
        }

        private void Awake() {
            _tmp = GetComponent<TextMeshProUGUI>();
        }
    }
}
