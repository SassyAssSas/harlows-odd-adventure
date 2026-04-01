using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class GameDataInstaller : MonoInstaller<GameDataInstaller> {
        [SerializeField]
        private GameData _gameData;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<GameData>()
                     .FromScriptableObject(_gameData)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_gameData, "GameData was null.");
        }
    }
}
