using UnityEngine;
using UnityEngine.UI;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(Image))]
    public class ActionButton : MenuButton {
        [SerializeField, GetComponent]
        private Image _image;

        [SerializeField]
        private Sprite _selectedSprite;

        [SerializeField]
        private Sprite _deselectedSprite;
        
        private bool _selected;
        public override bool Selected {
            get => _selected;
            set {
                _selected = value;

                _image.sprite = _selected ? _selectedSprite : _deselectedSprite;
            } 
        }
    }
}
