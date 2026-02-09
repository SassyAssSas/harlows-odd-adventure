using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Violoncello.Harlow.Credits {
    public class ImageViewPool : MonoMemoryPool<Vector2, Sprite, Image> {
        protected override void Reinitialize(Vector2 position, Sprite sprite, Image image) {
            image.rectTransform.anchoredPosition = position;
            image.sprite = sprite;
            image.SetNativeSize();
        }
    }
}
