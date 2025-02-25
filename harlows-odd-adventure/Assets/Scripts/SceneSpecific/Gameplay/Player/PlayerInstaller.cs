using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class PlayerInstaller : MonoInstaller<PlayerInstaller> {
        [SerializeField]
        private Player _player;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<Player>()
                     .FromInstance(_player)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_player, "Player was null.");
        }
    }
}
