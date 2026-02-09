using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Violoncello.Harlow.Credits {
    public class ImageViewPoolInstaller : MonoInstaller {
        [SerializeField]
        private RectTransform _parent;

        [SerializeField, Min(1)]
        private int _initialSize;

        public override void InstallBindings() {
            Container.BindMemoryPool<Image, ImageViewPool>()
                     .WithInitialSize(_initialSize)
                     .FromNewComponentOnNewGameObject()
                     .UnderTransform(_parent);
        }
    }
}
