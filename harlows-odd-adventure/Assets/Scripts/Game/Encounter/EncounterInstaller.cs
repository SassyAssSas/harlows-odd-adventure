using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Bluename.Encounters;
using Zenject;

namespace Violoncello.Bluename {
    public class EncounterInstaller : MonoInstaller {
        [SerializeField]
        private EncounterPresenter _presenter;

        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<EncounterPresenter>()
                     .FromInstance(_presenter)
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<EncounterView>()
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<EncounterModel>()
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_presenter, $"{_presenter.GetType()} was null.");
        }
    }
}
