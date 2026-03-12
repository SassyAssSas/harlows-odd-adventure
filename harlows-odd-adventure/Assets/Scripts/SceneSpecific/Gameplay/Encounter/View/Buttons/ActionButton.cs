using UnityEngine;
using UnityEngine.UI;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(Image))]
    public class ActionButton : MenuButton {
        [SerializeField, GetComponent]
        private Image _image;

        [Header("Sprites")]
        [SerializeField]
        private Sprite _deselectedSprite;

        [SerializeField]
        private Sprite _selectedSprite;

        [Header("Colors")]
        [SerializeField]
        private Color32 _defaultColor = new Color32(151, 57, 185, 255);

        [SerializeField]
        private Color32 _selectedColor = new Color32(179, 114, 203, 255);

        [SerializeField]
        private Color32 _disabledColor = new Color32(128, 128, 128, 255);

        private bool _selected;
        public override bool Selected {
            get => _selected;
            set {
                _selected = value;
               
                _image.sprite = value ? _selectedSprite : _deselectedSprite;
                UpdateColor();
            } 
        }

        private bool _buttonEnabled = true;
        public bool ButtonEnabled {
            get => _buttonEnabled;
            set {
                _buttonEnabled = value;
                UpdateColor();
            }
        }

        private void UpdateColor() {
            if (!ButtonEnabled) {
                _image.color = _disabledColor;
            }
            else if (Selected) {
                _image.color = _selectedColor;
            }
            else {
                _image.color = _defaultColor;
            }
        }
    }
}
