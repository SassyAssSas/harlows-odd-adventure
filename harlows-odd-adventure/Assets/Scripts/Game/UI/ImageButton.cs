using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Image))]
    public class ImageButton : MenuButton {
        [SerializeField]
        private Color _selectedColor;

        [SerializeField]
        private Color _deselectedColor;

        private Image _imageBuffer;
        private Image Image => this.GetComponentBuffer(ref _imageBuffer);
        public Sprite Sprite {
            get => Image.sprite;
            set => Image.sprite = value;
        }

        private bool _selected;
        public override bool Selected {
            get => _selected;
            set {
                _selected = value;

                Image.color = value
                    ? _selectedColor
                    : _deselectedColor;
            }
        }
    }
}
