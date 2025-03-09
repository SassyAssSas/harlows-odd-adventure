using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class EncounterEnemyTurnState {
        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;
        private GameOver _gameOver;
        private SaveManager _saveManager;

        private EncounterView _view;
        private EncounterModel _model;

        private EncounterAudioConfig _audioConfig;

        [Inject]
        public EncounterEnemyTurnState(
            EncounterView view,
            EncounterModel model,
            EncounterAudioConfig audioConfig,
            AudioPlayer audioPlayer,
            SessionModel sessionModel,
            GameOver gameOver,
            SaveManager saveManager
        ) {
            _view = view;
            _model = model;

            _audioConfig = audioConfig;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
            _gameOver = gameOver;
            _saveManager = saveManager;
        }

        public IEnumerator<Routine> PerformRoutine(Encounter encounter, int turn, HeapContainer<EncounterTurnResult> result, CancellationToken cancellationToken) {
            DealGuaranteedDamage();

            if (!_sessionModel.PartyMembers.Any(c => c.Health != 0)) {
                yield return Routine.WaitForSubroutine(ShowGameOverScreenRoutine(cancellationToken));

                result.Value = EncounterTurnResult.Defeat;
                yield break;
            }

            yield return Routine.WaitForSubroutine(PeformProjectileAttack(cancellationToken));

            result.Value = EncounterTurnResult.InProgress;
        }

        private void DealGuaranteedDamage() {
            var selectedCharacters = new Dictionary<EncounterModel.CharacterModelWrapper, List<int>>();
            var aliveCharacters = _model.PartyMembers.Where(c => c.Item.CharacterModel.Health > 0).ToDoubleIdCollection();

            foreach (var pair in _model.Enemies) {
                var characterId = UnityEngine.Random.Range(0, aliveCharacters.Count);
                var character = aliveCharacters.GetAtOrderId(characterId);

                if (selectedCharacters.TryGetValue(character, out List<int> list)) {
                    list.Add(pair.FixedId);
                }
                else {
                    selectedCharacters.Add(character, new() { pair.FixedId });
                }
            }

            foreach (var pair in selectedCharacters) {
                var characterWrapper = pair.Key;
                var attackers = pair.Value;

                foreach (var enemyFixedId in attackers) {
                    var enemyModel = _model.Enemies.GetAtFixedId(enemyFixedId);

                    var damage = UnityEngine.Random.Range(enemyModel.MinAttack, enemyModel.MaxAttack + 1);

                    var defense = characterWrapper.IsDefending
                        ? Mathf.RoundToInt(characterWrapper.CharacterModel.GetTotalDefense() * 0.33f)
                        : characterWrapper.CharacterModel.GetTotalDefense();

                    damage = Mathf.Max(damage - defense, 1);

                    characterWrapper.CharacterModel.Health = Mathf.Max(characterWrapper.CharacterModel.Health - damage, 0);
                }
            }

            _view.Stats.UpdateContent();
            _audioPlayer.PlayOneShot(_audioConfig.EnemyDealingDamageSfx.Name);
        }

        private IEnumerator<Routine> PeformProjectileAttack(CancellationToken cancellationToken) {
            var firstEnemy = _model.Enemies.GetAtOrderId(0); // TEMP

            var attackStrategyId = UnityEngine.Random.Range(0, firstEnemy.Config.Attacks.Length);
            var attack = firstEnemy.Config.Attacks[attackStrategyId];

            yield return Routine.WaitForSubroutine(_view.Textbox.ChangeSizeRoutine(attack.BoxSize * 40f, cancellationToken));

            _view.Textbox.Hide();

            var onHit = new Action<Bullet>((bullet) => {
            });

            yield return Routine.WaitForSubroutine(_view.Dodgebox.PerformProjectileAttack(attack, onHit, cancellationToken));

            _view.Textbox.Show();

            yield return Routine.WaitForSubroutine(_view.Textbox.ChangeSizeRoutine(new Vector2(578f, 140f), cancellationToken));
        }

        private IEnumerator<Routine> ShowGameOverScreenRoutine(CancellationToken cancellationToken) {
            _audioPlayer.StopBackgroundMusic();

            _view.Cover.Show(0f);

            yield return Routine.WaitForSubroutine(_view.SoulExplosion.ShowRoutine());

            yield return Routine.WaitForSubroutine(_gameOver.ShowRoutine(cancellationToken));

            _view.DespawnAllEnemies();

            yield return Routine.WaitForSubroutine(_saveManager.ReinitializeSession());
        }
    }
}
