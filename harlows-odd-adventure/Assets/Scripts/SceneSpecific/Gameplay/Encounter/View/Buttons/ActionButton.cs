using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(Image))]
    public class ActionButton : MenuButton {
        [SerializeField]
        private Sprite _selectedSprite;

        [SerializeField]
        private Sprite _deselectedSprite;

        private Image _imageBuffer;
        private Image Image => this.GetComponentBuffer(ref _imageBuffer);

        private bool _selected;
        public override bool Selected {
            get => _selected;
            set {
                _selected = value;

                Image.sprite = _selected ? _selectedSprite : _deselectedSprite;
            } 
        }
    }
}
