using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    public class CoverInstaller : MonoInstaller {
        [SerializeField]
        private Cover _component;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<Cover>()
                     .FromInstance(_component)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_component, $"{_component.GetType()} instance was null.");
        }
    }
}
