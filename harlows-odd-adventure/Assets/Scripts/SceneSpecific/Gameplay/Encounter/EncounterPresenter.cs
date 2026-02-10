using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using System.Linq;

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

        private PlayerTurnState _playerTurnState;
        private EnemyTurnState _enemyTurnState;

        [Inject]
        private void Construct(
            EncounterView view,
            EncounterModel model, 
            PlayerTurnState playerTurnState,
            EnemyTurnState enemyTurnState,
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

        public IEnumerator<Routine> RunEncounterRoutine(Encounter encounter, Sprite background, bool canFlee, HeapContainer<EncounterResult> result, CancellationToken cancellationToken = default) {
            var previousMainCamera = Camera.main;
            previousMainCamera.enabled = false;
            _camera.enabled = true;
            
            _audioPlayer.StopBackgroundMusic();

            var previousBackgroundMusicName = _audioPlayer.CurrentBackgroundMusicName;
            var musicCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            if (encounter.MusicBuildup != null) {
                Routine.Run(_audioPlayer.PlayBuildupAndLoopBackgroundMusicRoutine(encounter.MusicBuildup.Name, encounter.MusicLoop.Name, musicCts.Token));
            }
            else {
                _audioPlayer.SetBackgroundMusic(encounter.MusicLoop.Name);
                _audioPlayer.PlayBackgroundMusic();
            }

            SpawnEnemies(encounter);
            SpawnStatusEffectIcons();
            AddPartyMembers();

            _model.Encounter = encounter;
            _model.TensionPoints = _sessionModel.PartyMembers.Select(m => m.BoostSlot.TryGetEquipment(out BoostItem boost) ? boost.StartTensionPointsAddition : 0)
                                                             .Sum();

            _view.Background.sprite = background;
            _view.Stats.UpdateContent();
            _view.TensionPointsBar.SetValue(_model.TensionPoints, false);

            _view.Textbox.Show();
            _view.Textbox.SetSizeToDefault();
            _view.Textbox.SetPositionToDefault();

            _view.Cover.Hide(0.5f);

            yield return Routine.WaitForSubroutine(RunTurnsRoutine(encounter, canFlee, result, cancellationToken));

            musicCts.Cancel();
            musicCts.Dispose();

            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(previousBackgroundMusicName);

            yield return Routine.WaitForSubroutine(_view.Cover.ShowRoutine(0.5f));
            yield return Routine.WaitForSeconds(0.2f);

            _view.DespawnAllEffectIconGroups();
            _view.DespawnAllEnemies();
            _model.Reset();

            _camera.enabled = false;
            previousMainCamera.enabled = true;
        }

        private void SpawnStatusEffectIcons() {
            for (int i = 0; i < _view.EnemyViews.Count; i++) {
                _view.SpawnEffectIconGroupOnEnemyOrderId(i, i);
            }
        }

        private void SpawnEnemies(Encounter encounter) {
            for (int i = 0; i < encounter.Enemies.Length; i++) {
                var enemy = encounter.Enemies[i];

                _view.SpawnEnemy(i, enemy.Position, enemy.Config);
                _model.Enemies.Add(i, new EnemyModel(enemy.Config, enemy.Priority, enemy.Level));
            }
        }

        private void AddPartyMembers() {
            for (int i = 0; i < _sessionModel.PartyMembers.Count; i++) {
                _model.PartyMembers.Add(i, new(_sessionModel.PartyMembers[i]));
            }
        }

        private IEnumerator<Routine> RunTurnsRoutine(Encounter encounter, bool canFlee, HeapContainer<EncounterResult> result, CancellationToken cancellationToken) {
            var turnResult = new HeapContainer<EncounterTurnResult>();

            var turn = 0;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_playerTurnState.PerformRoutine(encounter, turn, canFlee, turnResult, cancellationToken));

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
