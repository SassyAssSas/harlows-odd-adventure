using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class PercentageValueDisplay : MonoBehaviour {
        [SerializeField, GetComponent]
        private TextMeshProUGUI _textMeshPro;

        [SerializeField]
        private bool _displayMaxOnFull;

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, 100);

                _value = value;

                _textMeshPro.text = value == 100 && _displayMaxOnFull
                    ? "MAX"
                    : $"{value}%";
            }
        }
    }
}
