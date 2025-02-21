using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Bluename {
    public abstract class MonoInstallerFromInstance<T> : MonoInstaller where T : class {
        [SerializeField]
        private T _component;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<T>()
                     .FromInstance(_component)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_component, $"{_component.GetType()} instance was null.");
        }
    }
}
