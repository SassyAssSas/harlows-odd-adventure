using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Bluename {
    public class PlayerDataInstaller : MonoInstaller<PlayerDataInstaller> {
        [SerializeField]
        private PlayerData _playerData;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<PlayerData>()
                     .FromComponentInNewPrefab(_playerData)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_playerData, "PlayerData prefab was null.");
        }
    }
}
