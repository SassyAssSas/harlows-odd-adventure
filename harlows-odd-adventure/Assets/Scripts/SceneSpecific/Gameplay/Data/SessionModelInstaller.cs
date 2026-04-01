using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class SessionModelInstaller : MonoInstaller<SessionModelInstaller> {
        [SerializeField]
        private SessionModel _playerData;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<SessionModel>()
                     .FromInstance(_playerData)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_playerData, "PlayerData was null.");
        }
    }
}
