using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class SlashValueDisplay : MonoBehaviour {
        [SerializeField, GetComponent]
        private TextMeshProUGUI _textMeshPro;

        private int _value;
        public int Value {
            get => _value;
            set {
                _value = value;

                _textMeshPro.text = $"{_value}/{_maxValue}";
            }
        }

        private int _maxValue;
        public int MaxValue {
            get => _maxValue;
            set {
                _maxValue = value;

                _textMeshPro.text = $"{_value}/{_maxValue}";
            }
        }
    }
}
