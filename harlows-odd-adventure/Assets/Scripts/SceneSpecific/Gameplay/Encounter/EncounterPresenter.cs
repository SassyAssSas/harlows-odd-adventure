using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterPresenter : MonoBehaviour {
        [SerializeField]
        private Camera _camera;
        
        [Header("Button Selectors")]
        [SerializeField]
        private ListButtonSelector _actionButtonSelector;        

        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        private EncounterView _view;
        private EncounterModel _model;

        private PlayerTurnStrategy _playerTurnState;
        private EncounterEnemyTurnState _enemyTurnState;

        [Inject]
        private void Construct(
            EncounterView view,
            EncounterModel model, 
            PlayerTurnStrategy playerTurnState,
            EncounterEnemyTurnState enemyTurnState,
            AudioPlayer audioPlayer,
            SessionModel sessionModel
        ) {
            _view = view;
            _model = model;

            _playerTurnState = playerTurnState;
            _enemyTurnState = enemyTurnState;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> RunEncounterRoutine(Encounter encounter, HeapContainer<EncounterResult> result, CancellationToken cancellationToken = default) {
            var previousCamera = Camera.current;
            _camera.enabled = true;
            Camera.SetupCurrent(_camera);

            _view.Background.sprite = encounter.Background;
            _view.Stats.UpdateContent();
            _view.TensionPointsBar.SetValue(_model.TensionPoints, false);

            _view.Cover.Hide(0.5f);

            var previousBackgroundMusic = _audioPlayer.CurrentBackgroundMusicName; 

            _audioPlayer.SetBackgroundMusic(encounter.Music.Name);
            _audioPlayer.PlayBackgroundMusic();

            SpawnEnemies(encounter);
            SpawnStatusEffectIcons();
            AddPartyMembers();

            yield return Routine.WaitForSubroutine(RunTurnsRoutine(encounter, result, cancellationToken));

            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(previousBackgroundMusic);

            yield return Routine.WaitForSubroutine(_view.Cover.ShowRoutine(0.5f));
            yield return Routine.WaitForSeconds(0.2f);

            _view.DespawnAllEffectIconGroups();
            _view.DespawnAllEnemies();
            _model.Reset();

            _audioPlayer.Stop(encounter.Music.Name);

            Camera.SetupCurrent(previousCamera);
            _camera.enabled = false;
        }

        private void SpawnStatusEffectIcons() {
            for (int i = 0; i < _view.EnemyViews.Count; i++) {
                _view.SpawnEffectIconGroupOnEnemyOrderId(i, i);
            }
        }

        private void SpawnEnemies(Encounter encounter) {
            for (int i = 0; i < encounter.Enemies.Length; i++) {
                var enemy = encounter.Enemies[i];

                _view.SpawnEnemy(i, enemy.Position, enemy.EnemyConfig.Sprite);
                _model.Enemies.Add(i, new(enemy.EnemyConfig));
            }
        }

        private void AddPartyMembers() {
            for (int i = 0; i < _sessionModel.PartyMembers.Count; i++) {
                _model.PartyMembers.Add(i, new(_sessionModel.PartyMembers[i]));
            }
        }

        private IEnumerator<Routine> RunTurnsRoutine(Encounter encounter, HeapContainer<EncounterResult> result, CancellationToken cancellationToken) {
            var turnResult = new HeapContainer<EncounterTurnResult>();

            var turn = 0;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_playerTurnState.PerformRoutine(encounter, turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                yield return Routine.WaitForSubroutine(_enemyTurnState.PerformRoutine(encounter, turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                turn++;
            }
        }
    }
}
