using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class PartyManagerInstaller : MonoInstaller<PartyManagerInstaller> {
        [SerializeField]
        private PartyManager _partyManager;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<PartyManager>()
                     .FromInstance(_partyManager)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_partyManager, "PartyManager was null.");
        }
    }
}
