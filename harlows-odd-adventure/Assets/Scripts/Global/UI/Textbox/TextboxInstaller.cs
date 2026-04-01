using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    public class TextboxInstaller : MonoInstaller<TextboxInstaller> {
        [SerializeField]
        private Textbox _textboxPrefab;

        [SerializeField]
        private Canvas _canvas;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<Textbox>()
                     .FromComponentInNewPrefab(_textboxPrefab)
                     .UnderTransform(_canvas.transform)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_textboxPrefab, "Textbox prefab was null.");
            Assert.IsNotNull(_canvas, "Canvas was null.");
        }
    }
}
