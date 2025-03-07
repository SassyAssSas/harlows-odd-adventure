using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class PercentageValueDisplay : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private int _value;
        public int Value {
            get => _value;
            set {
                value = Mathf.Clamp(value, 0, 100);

                _value = value;

                TextMeshPro.text = $"{value}%";
            }
        }
    }
}
