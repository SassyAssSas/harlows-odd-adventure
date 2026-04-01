using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class CameraInstaller : MonoInstaller {
        [SerializeField]
        private CameraBehaviour _component;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<CameraBehaviour>()
                     .FromInstance(_component)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_component, $"{_component.GetType()} instance was null.");
        }
    }
}
