using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class RoomManagerInstaller : MonoInstaller<RoomManagerInstaller> {
        [SerializeField]
        private RoomManager _roomManager;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<RoomManager>()
                     .FromInstance(_roomManager)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_roomManager, "RoomManager was null.");
        }
    }
}
