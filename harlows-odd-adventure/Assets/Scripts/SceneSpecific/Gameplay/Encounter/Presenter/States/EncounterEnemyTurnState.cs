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

        private EncounterView _view;
        private EncounterModel _model;

        private EncounterAudioConfig _audioConfig;

        [Inject]
        public EncounterEnemyTurnState(EncounterView view, EncounterModel model, EncounterAudioConfig audioConfig, AudioPlayer audioPlayer, SessionModel sessionModel) {
            _view = view;
            _model = model;

            _audioConfig = audioConfig;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> PerformRoutine(Encounter encounter, HeapContainer<bool> finishEncounter, CancellationToken cancellationToken) {
            DealGuaranteedDamage();

            if (!_sessionModel.PartyMembers.Any(c => c.Health != 0)) {
                finishEncounter.Value = true;
                yield break;
            }

            yield return Routine.WaitForSubroutine(PeformProjectileAttack(cancellationToken));

            yield break;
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
    }
}
