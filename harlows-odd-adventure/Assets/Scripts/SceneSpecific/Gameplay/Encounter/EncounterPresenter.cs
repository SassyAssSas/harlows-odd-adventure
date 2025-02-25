using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterPresenter : MonoBehaviour {
        [SerializeField]
        private Camera _camera;
        
        [Header("Button Selectors")]
        [SerializeField]
        private ListButtonSelector _actionButtonSelector;        

        private InputService input;

        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        private EncounterView _view;
        private EncounterModel _model;

        private EncounterPlayerTurnState _playerTurnState;
        private EncounterEnemyTurnState _enemyTurnState;

        [Inject]
        private void Construct(
            EncounterView view,
            EncounterModel model,
            EncounterPlayerTurnState playerTurnState,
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

        private void Awake() {
            input = new();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public IEnumerator<Routine> RunEncounterRoutine(Encounter encounter, HeapContainer<bool> didWin = null, CancellationToken cancellationToken = default) {
            var previousCamera = Camera.current;
            _camera.enabled = true;
            Camera.SetupCurrent(_camera);

            _view.Background.sprite = encounter.Background;
            _view.Stats.UpdateContent();

            _view.Cover.Hide(0.5f);

            var previousBackgroundMusic = _audioPlayer.CurrentBackgroundMusicName; 

            _audioPlayer.SetBackgroundMusic(encounter.Music.Name);
            _audioPlayer.PlayBackgroundMusic();

            var finishEncounter = new HeapContainer<bool>();

            for (int i = 0; i < encounter.Enemies.Length; i++) {
                var enemy = encounter.Enemies[i];

                _view.SpawnEnemy(i, enemy.Position, enemy.EnemyConfig.Sprite);
                _model.Enemies.Add(i, new(enemy.EnemyConfig));
            }

            for (int i = 0; i < _sessionModel.PartyMembers.Count; i++) {
                _model.PartyMembers.Add(i, new(_sessionModel.PartyMembers[i]));
            }

            var turn = 0;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_playerTurnState.PerformRoutine(encounter, turn, finishEncounter, cancellationToken));

                if (finishEncounter) {
                    if (didWin != null) {
                        didWin.Value = true;
                    }

                    break; 
                }

                yield return Routine.WaitForSubroutine(_enemyTurnState.PerformRoutine(encounter, finishEncounter, cancellationToken));

                if (finishEncounter) {
                    if (didWin != null) {
                        didWin.Value = false;
                    }

                    break;
                }

                turn++;
            }

            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(previousBackgroundMusic);

            yield return Routine.WaitForSubroutine(_view.Cover.ShowRoutine(0.5f));
            yield return Routine.WaitForSeconds(0.2f);

            _view.DespawnAllEnemies();
            _model.Clear();

            _audioPlayer.Stop(encounter.Music.Name);
            /* 
             switch (battleResult.Value) {
                 case BattleResult.Won:
                     var experience = 0;
                     var gold = 0;

                     foreach (var enemy in encounter.Enemies) {
                         experience += enemy.EnemyConfig.Experience;
                         gold += enemy.EnemyConfig.Gold;
                     }

                     _sessionModel.Gold += gold;

                     var leveledUp = false;

                     foreach (var member in _sessionModel.PartyMembers) {
                         var level = member.Level;

                         member.Experience += experience;

                         if (member.Level != level) {
                             leveledUp = true;
                             member.Health = member.MaxHealth;
                         }
                     }

                     if (leveledUp) {
                         _view.Stats.UpdateContent();
                         _audioPlayer.PlayOneShot(_levelUpSfx.Name);
                     }

                     var line = new DialogueLine(
                         text: $"* YOU WON!\n" +
                               $"* You earned {experience} EXP and {gold} gold.\n" +
                               (leveledUp ? "* Your party has leveled up!" : string.Empty),
                         charactersPerSecond: 25,
                         soundMode: SoundMode.Repeat,
                         sound: _textSfx
                     );

                     yield return Routine.WaitForSubroutine(_view.Textbox.DisplayLineRoutine(line, cancellationToken, false, true, false));

                     yield return Routine.WaitForSubroutine(_view.Cover.ShowRoutine(0.5f));
                     yield return Routine.WaitForSeconds(0.2f);

                     _view.DespawnAllEnemies();
                     break;
                 case BattleResult.Died:
                     _view.Cover.Show(0f);

                     yield return Routine.WaitForSubroutine(_view.SoulExplosion.ShowRoutine());

                     yield return Routine.WaitForSubroutine(_gameOver.ShowRoutine(cancellationToken));

                     _view.DespawnAllEnemies();

                     yield return Routine.WaitForSubroutine(_saveManager.ReinitializeSession());
                     break;
                 case BattleResult.Fled:
                     yield return Routine.WaitForSubroutine(_view.Cover.ShowRoutine(0.5f));
                     yield return Routine.WaitForSeconds(0.2f);

                     _view.DespawnAllEnemies();
                     break;
             }
             */

            Camera.SetupCurrent(previousCamera);
            _camera.enabled = false;
        }
    }
}
