using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Bluename.Encounters;
using Zenject;

namespace Violoncello.Bluename {
    public class EncounterStarterInstaller : MonoInstaller {
        [SerializeField]
        private EncounterStarter _encounterStarter;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<EncounterStarter>()
                     .FromInstance(_encounterStarter)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_encounterStarter, $"{_encounterStarter.GetType()} was null.");
        }
    }
}