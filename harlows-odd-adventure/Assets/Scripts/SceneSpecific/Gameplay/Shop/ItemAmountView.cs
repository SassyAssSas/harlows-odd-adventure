using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    public class ItemAmountView : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private int _amount;
        public int Amount {
            get => _amount;
            set {
                _amount = value;

                TextMeshPro.text = $"{value}/99";
            }
        }
    }
}
