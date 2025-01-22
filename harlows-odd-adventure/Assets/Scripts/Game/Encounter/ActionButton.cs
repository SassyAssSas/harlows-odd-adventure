using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Image), typeof(RectTransform))]
    public class ActionButton : MonoBehaviour {
        [SerializeField]
        private Sprite _selectedSprite;

        [SerializeField]
        private Sprite _deselectedSprite;

        public RectTransform RectTransform => _rectTransform;

        public bool Selected { get; private set; }

        private Image _image;
        private RectTransform _rectTransform;

        private void Awake() {
            _image = GetComponent<Image>();
            _rectTransform = GetComponent<RectTransform>();
        }

        public void SetSelected(bool value) {
            Selected = value;

            _image.sprite = Selected ? _selectedSprite : _deselectedSprite;
        }
    }
}
