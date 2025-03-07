using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class SlashValueDisplay : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private int _value;
        public int Value {
            get => _value;
            set {
                _value = value;

                TextMeshPro.text = $"{_value}/{_maxValue}";
            }
        }

        private int _maxValue;
        public int MaxValue {
            get => _maxValue;
            set {
                _maxValue = value;

                TextMeshPro.text = $"{_value}/{_maxValue}";
            }
        }
    }
}
