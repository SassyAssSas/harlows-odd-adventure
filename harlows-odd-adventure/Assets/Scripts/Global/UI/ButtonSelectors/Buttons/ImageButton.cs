using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(Image))]
    public class ImageButton : MenuButton {
        [SerializeField, GetComponent]
        private Image _image;

        [SerializeField]
        private Color _selectedColor = Color.white;
        public Color SelectedColor {
            get => _selectedColor;
            set {
                _selectedColor = value;
                
                UpdateColor();
            }
        }

        [SerializeField]
        private Color _deselectedColor = Color.white;
        public Color DeselectedColor {
            get => _deselectedColor;
            set {
                _deselectedColor = value;

                UpdateColor();
            }
        }

        public Sprite Sprite {
            get => _image.sprite;
            set => _image.sprite = value;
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
            _image.color = _selected
                    ? _selectedColor
                    : _deselectedColor;
        }

        public void Initialize(Sprite sprite, Color selectedColor) {
            Sprite = sprite;
            SelectedColor = selectedColor;
        }
    }
}
