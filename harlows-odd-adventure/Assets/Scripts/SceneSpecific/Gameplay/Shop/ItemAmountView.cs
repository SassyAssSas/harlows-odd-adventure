using TMPro;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class ItemAmountView : MonoBehaviour {
        [SerializeField, GetComponent]
        private TextMeshProUGUI _textMeshPro;

        private int _amount;
        public int Amount {
            get => _amount;
            set {
                _amount = value;

                _textMeshPro.text = $"{value}/99";
            }
        }
    }
}
