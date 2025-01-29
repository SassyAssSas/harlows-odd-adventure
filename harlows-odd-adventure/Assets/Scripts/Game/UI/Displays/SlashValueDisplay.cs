using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class SlashValueDisplay : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, _maxValue);

                _value = value;

                TextMeshPro.text = $"{_value}/{_maxValue}";
            }
        }

        private int _maxValue;
        public int MaxValue {
            get => _maxValue;
            set {
                _maxValue = value;
                _value = Mathf.Clamp(value, 0, _maxValue);

                TextMeshPro.text = $"{_value}/{_maxValue}";
            }
        }
    }
}
