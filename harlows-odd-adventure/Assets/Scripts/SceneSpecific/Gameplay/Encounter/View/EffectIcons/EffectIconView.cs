using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Harlow.Gameplay {
    public class EffectIconView : MonoBehaviour {
        [SerializeField]
        private Image _iconView;
        public Sprite Sprite {
            get => _iconView.sprite;
            set => _iconView.sprite = value;
        }

    }
}
