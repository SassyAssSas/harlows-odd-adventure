using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Image))]
    public class ImageButton : MenuButton {
        [SerializeField]
        private Color _selectedColor;
        public Color SelecterColor {
            get => _selectedColor;
            set {
                _selectedColor = value;
                
                UpdateColor();
            }
        }

        [SerializeField]
        private Color _deselectedColor;
        public Color DeselectedColor {
            get => _deselectedColor;
            set {
                _deselectedColor = value;

                UpdateColor();
            }
        }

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

                UpdateColor();
            }
        }

        private void UpdateColor() {
            Image.color = _selected
                    ? _selectedColor
                    : _deselectedColor;
        }
    }
}
