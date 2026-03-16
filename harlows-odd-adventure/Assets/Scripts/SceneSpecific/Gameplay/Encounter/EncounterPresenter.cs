using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterPresenter : MonoBehaviour { // TODO: Is this class really needed at this point?
        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        private EncounterView _view;
        private EncounterModel _model;

        private PlayerTurnState _playerTurnState;
        private EnemyTurnState _enemyTurnState;

        [Inject]
        private void Construct(EncounterView view, EncounterModel model, PlayerTurnState playerTurnState, EnemyTurnState enemyTurnState,  AudioPlayer audioPlayer,  SessionModel sessionModel  ) {
            _view = view;
            _model = model;
            _playerTurnState = playerTurnState;
            _enemyTurnState = enemyTurnState;
            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }
        
        public IEnumerator<Routine> RunEncounterRoutine(EncounterStrategy encounterStrategy, bool fleeable, HeapContainer<EncounterResult> result, CancellationToken cancellationToken = default) {
            encounterStrategy.Initialize(_view, _model, _playerTurnState, _enemyTurnState, _sessionModel, _audioPlayer);

            yield return Routine.WaitForSubroutine(encounterStrategy.PerformRoutine(result, fleeable, cancellationToken));
        }
    }
}
