using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Harlow.Gameplay {
    public class ItemInfoCharacterStatsDeltaView : MonoBehaviour {
        [SerializeField]
        private Image _iconDisplay;

        [SerializeField]
        private LabelValueView<int> _attackDeltaDisplay;

        [SerializeField]
        private LabelValueView<int> _defenseDeltaDisplay;

        public void Initialize(Sprite icon, int attackDelta, int defenseDelta) {
            _iconDisplay.sprite = icon;
            _attackDeltaDisplay.Value = attackDelta;
            _defenseDeltaDisplay.Value = defenseDelta;
        }
    }
}
