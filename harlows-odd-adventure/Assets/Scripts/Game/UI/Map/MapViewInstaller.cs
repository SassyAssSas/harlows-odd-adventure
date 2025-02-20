using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Bluename {
    public class MapViewInstaller : MonoInstaller {
        [SerializeField]
        private MapView _component;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<MapView>()
                     .FromInstance(_component)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_component, $"{_component.GetType()} instance was null.");
        }
    }
}
