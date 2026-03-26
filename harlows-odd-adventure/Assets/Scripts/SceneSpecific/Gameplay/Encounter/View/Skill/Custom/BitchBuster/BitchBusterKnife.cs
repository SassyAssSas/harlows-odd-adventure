using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Harlow.Gameplay {
    public class BitchBusterKnife : PixelPerfectRectTransform {
        [SerializeField]
        private Image[] _images;

        public void Move(Vector2 position) {
            RawAnchoredPosition = position;
        }
    }
}
