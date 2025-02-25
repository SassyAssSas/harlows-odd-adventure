using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Harlow.Gameplay.Encounters;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class EncounterInstaller : MonoInstaller {
        [SerializeField]
        private EncounterPresenter _presenter;

        [SerializeField]
        private EncounterView _view;

        [SerializeField]
        private EncounterAudioConfig _audioConfig;

        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<EncounterEnemyTurnState>()
                    .AsTransient();

            Container.BindInterfacesAndSelfTo<EncounterPlayerTurnState>()
                     .AsTransient();

            Container.BindInterfacesAndSelfTo<EncounterAudioConfig>()
                     .FromInstance(_audioConfig)
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<EncounterPresenter>()
                     .FromInstance(_presenter)
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<EncounterView>()
                     .FromInstance(_view)
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<EncounterModel>()
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_presenter, $"{_presenter.GetType()} was null.");
        }
    }
}
