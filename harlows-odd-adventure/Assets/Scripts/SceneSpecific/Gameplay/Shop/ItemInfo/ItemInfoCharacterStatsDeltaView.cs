using UnityEngine;
using UnityEngine.UI;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Shop {
    public class ItemInfoCharacterStatsDeltaView : MonoBehaviour {
        [SerializeField]
        private Image _iconDisplay;

        [SerializeField]
        private LabelValueView<int> _attackDeltaDisplay;

        [SerializeField]
        private LabelValueView<int> _defenseDeltaDisplay;

        [SerializeField]
        private Color _inactiveColor;

        public void Initialize(Sprite icon, Color color, int attackDelta, int defenseDelta) {
            _iconDisplay.sprite = icon;
            _iconDisplay.color = color;

            _attackDeltaDisplay.gameObject.SetActive(true);
            _attackDeltaDisplay.Value = attackDelta;

            _defenseDeltaDisplay.gameObject.SetActive(true);
            _defenseDeltaDisplay.Value = defenseDelta;
        }

        public void Initialize(Sprite icon) {
            _iconDisplay.sprite = icon;
            _iconDisplay.color = _inactiveColor;

            _attackDeltaDisplay.gameObject.SetActive(false);
            _defenseDeltaDisplay.gameObject.SetActive(false);
        }
    }
}
