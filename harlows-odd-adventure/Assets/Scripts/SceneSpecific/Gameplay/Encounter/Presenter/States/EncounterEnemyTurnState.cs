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
            var targets = SelectTargets();

            if (targets.Count > 0) { // Might skip turn completely depending on the status effects
                yield return Routine.WaitForSeconds(0.25f);

                yield return Routine.WaitForSubroutine(DealGuaranteedDamageRoutine(targets, cancellationToken));

                if (!_sessionModel.PartyMembers.Any(c => c.Health != 0)) {
                    yield return Routine.WaitForSubroutine(ShowGameOverScreenRoutine(cancellationToken));

                    result.Value = EncounterTurnResult.Defeat;
                    yield break;
                }

                yield return Routine.WaitForSubroutine(PeformProjectileAttack(cancellationToken));
            }

            UpdateStatusEffects();
        }

        private void UpdateStatusEffects() {
            foreach (var enemy in _model.Enemies) {
                enemy.Item.StatusEffects.SkipTurn();

                _view.EffectIconViews.GetAtOrderId(enemy.OrderId)
                                     .Reinitialize(enemy.Item.StatusEffects);
            }
        }

        private List<EnemyIdCharacterIdPair> SelectTargets() {
            var aliveCharacters = _model.PartyMembers.Where(c => c.Item.CharacterModel.Health > 0)
                                                     .Select(c => c.FixedId)
                                                     .ToArray();

            var enabledEnemies = _model.Enemies.Where(e => !e.Item.StatusEffects.Any(s => s.Config.Effects.HasFlag(Effect.SkipTurn)))
                                               .Select(e => e.FixedId)
                                               .ToArray();

            var pairs = new List<EnemyIdCharacterIdPair>();

            foreach (var enemyFixedId in enabledEnemies) {
                var characterFixedId = aliveCharacters[UnityEngine.Random.Range(0, aliveCharacters.Length)];

                pairs.Add(new(enemyFixedId, characterFixedId));
            }

            return pairs;
        }

        private IEnumerator<Routine> DealGuaranteedDamageRoutine(List<EnemyIdCharacterIdPair> targets, CancellationToken cancellationToken) {
            foreach (var pair in targets) {
                if (cancellationToken.IsCancellationRequested) {
                    yield break;
                }

                var characterModelWrapper = _model.PartyMembers.GetAtFixedId(pair.CharacterFixedId);
                var enemyModel = _model.Enemies.GetAtFixedId(pair.EnemyFixedId);
                var enemyView = _view.EnemyViews.GetAtFixedId(pair.EnemyFixedId);

                _view.NarrationTextTyper.SetTextImmediately($"* {enemyModel.Name} attacks\n  {characterModelWrapper.CharacterModel.Name}!");

                _audioPlayer.PlayOneShot(_audioConfig.EnemyChargingUp.Name);

                yield return Routine.WaitForSubroutine(enemyView.ChargeRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(0.5f);

                var damage = UnityEngine.Random.Range(enemyModel.MinAttack, enemyModel.MaxAttack + 1);

                var defense = characterModelWrapper.IsDefending
                    ? Mathf.RoundToInt(characterModelWrapper.CharacterModel.GetTotalDefense() * 0.33f)
                    : characterModelWrapper.CharacterModel.GetTotalDefense();

                damage = Mathf.Max(damage - defense, 1);

                characterModelWrapper.CharacterModel.Health = Mathf.Max(characterModelWrapper.CharacterModel.Health - damage, 0);

                _view.Stats.UpdateContent();
                _audioPlayer.PlayOneShot(_audioConfig.EnemyDealingDamageSfx.Name);

                yield return Routine.WaitForSeconds(0.5f);

                _view.NarrationTextTyper.Clear();

                yield return Routine.WaitForSeconds(0.15f);
            }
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

        private readonly struct EnemyIdCharacterIdPair {
            public readonly int EnemyFixedId { get; }
            public readonly int CharacterFixedId { get; }

            public EnemyIdCharacterIdPair(int enemyId, int characterId) {
                EnemyFixedId = enemyId;
                CharacterFixedId = characterId;
            }
        }
    }
}
