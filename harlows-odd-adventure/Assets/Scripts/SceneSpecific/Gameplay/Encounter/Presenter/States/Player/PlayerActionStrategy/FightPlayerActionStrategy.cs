using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;
using UnityEngine;
using System.Linq;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class FightPlayerActionStrategy : PlayerActionStrategy<FightPlayerAction> {
        private SessionModel _sessionModel;
        private AudioPlayer _audioPlayer;
        private EncounterAudioConfig _audioConfig;

        private const int MaxTensionPointsForHit = 5;

        private static readonly Color DefaultSlashColor = new Color(1f, 0.411764705f, 0.411764705f);

        public FightPlayerActionStrategy(
            EncounterView view,
            EncounterModel model,
            SessionModel sessionModel,
            AudioPlayer audioPlayer,
            EncounterAudioConfig audioConfig
        ) : base(view, model)
        {
            _sessionModel = sessionModel;
            _audioPlayer = audioPlayer;
            _audioConfig = audioConfig;
        }

        public override IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken, FightPlayerAction[] actions) {
            if (actions.Length > 0) {
                View.ReticleTarget.gameObject.SetActive(true);
                View.ReticleTarget.ResetBackground();

                var awaiters = new RoutineAwaiter[actions.Length];

                for (int i = 0; i < actions.Length; i++) {
                    var wrapper = Model.PartyMembers[actions[i].CharacterId];

                    var reticleQueueSettings = new ReticleQueueSettings(
                        amount: 1,
                        rowOrderId: i,
                        totalRowsAmount: actions.Length,
                        firstSpawnDelaySeconds: Random.Range(0, 0.15f) + i * 0.33f,
                        spawnDelaySeconds: 0,
                        spawnSide: (ReticleSpawnSide)Random.Range(0, 2),
                        color: _sessionModel.PartyMembers.Count == 1
                            ? Color.white
                            : wrapper.CharacterModel.AssociatedColor,
                        hitSoundName: string.Empty
                    );

                    var enemyOrderId = actions[i].EnemyOrderId < Model.Enemies.Count
                        ? actions[i].EnemyOrderId
                        : Model.Enemies.Count - 1;

                    awaiters[i] = Routine.Run(HitEnemyRoutine(i, enemyOrderId, wrapper, reticleQueueSettings, cancellationToken));
                }

                yield return Routine.WaitForAll(awaiters);
            }

            if (actions.Length == 0 && !Model.Enemies.Any(e => e.Item.StatusEffects.HasEffect(Effect.Bleeding))) {
                yield break;
            }

            yield return Routine.WaitForSeconds(0.25f, cancellationToken);

            // Applying bleeding damage
            var appliedBleedingDamage = false;
            var bleedingText = string.Empty;
            var bleedingEnemiesAmount = 0;

            for (int i = 0; i < Model.Enemies.Count; i++) {
                var enemyModel = Model.Enemies.GetAtOrderId(i);

                if (enemyModel.StatusEffects.HasEffect(Effect.Bleeding)) {
                    ApplyBleedingDamage(i, cancellationToken);

                    bleedingText += $"* {enemyModel.Name} is bleeding.\n";
                    bleedingEnemiesAmount++;
                }

                appliedBleedingDamage = true;
            }
            
            if (appliedBleedingDamage) {
                if (actions.Length == 0) {
                    if (bleedingEnemiesAmount > 3) {
                        View.NarrationTextTyper.SetTextImmediately("* Several enemies are bleeding.");
                    }
                    else {
                        View.NarrationTextTyper.SetTextImmediately(bleedingText);
                    }
                }

                yield return Routine.WaitForSeconds(0.25f, cancellationToken);
            }
            
            // Removing dead enemies
            var removedEnemies = false;

            for (int i = Model.Enemies.Count - 1; i >= 0; i--) {
                var element = Model.Enemies.GetAtOrderIdWithMeta(i);

                if (element.Item.Health <= 0) {
                    Model.Enemies.RemoveAtFixedId(element.FixedId);
                    View.DespawnEffectIconGroup(element.FixedId);
                    Routine.Run(View.DespawnEnemyAnimatedRoutine(element.FixedId));

                    removedEnemies = true;
                }
            }
            
            if (removedEnemies && _audioConfig.DeathScreams.Length != 0) {
                var screamId = Random.Range(0, _audioConfig.DeathScreams.Length);

                _audioPlayer.PlayOneShot(_audioConfig.DeathScreams[screamId].Name);
            }

            yield return Routine.WaitForSeconds(1f, cancellationToken);

            Routine.Run(View.AnimateAndDespawnAllDamageDisplaysRoutine());
            Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());

            yield return Routine.WaitForSubroutine(View.ReticleTarget.DisappearRoutine(cancellationToken));

            View.ReticleTarget.gameObject.SetActive(false);
            View.NarrationTextTyper.Clear();
        }

        private IEnumerator<Routine> HitEnemyRoutine(int id, int enemyOrderId, EncounterModel.CharacterModelWrapper wrapper, ReticleQueueSettings reticlesQueueSettings, CancellationToken cancellationToken) {
            var characterModel = wrapper.CharacterModel;
            var accuracy = new HeapContainer<float>();

            yield return Routine.WaitForSubroutine(View.ReticleTarget.HitRoutine(accuracy, reticlesQueueSettings, cancellationToken));

            // Forgiving slight inaccuracy
            if (accuracy >= 0.975f) {
                accuracy.Value = 1f;
            }

            var slashColor = _sessionModel.PartyMembers.Count > 1
                ? characterModel.AssociatedColor
                : DefaultSlashColor;
            
            View.SpawnSlashOnEnemyOrderId(id, enemyOrderId, slashColor);

            _audioPlayer.PlayOneShot(_audioConfig.SlashSfx.Name);

            yield return Routine.WaitForSubroutine(View.SlashAnimateAndDespawnRoutine(id));

            var enemyModel = Model.Enemies.GetAtOrderId(enemyOrderId);

            var damage = CalculateDamage(wrapper, enemyModel, accuracy);
           
            var startFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            enemyModel.Health = Mathf.Max(enemyModel.Health - damage, 0);

            var targetFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            if (!View.DamageViews.ContainsFixedId(enemyOrderId)) {
                View.SpawnDamageDisplayOnEnemyOrderId(enemyOrderId, startFilling, enemyOrderId);
            }

            var damageView = View.DamageViews.GetAtFixedId(enemyOrderId);
            
            if (accuracy == 0) {
                var color = _sessionModel.PartyMembers.Count > 1
                    ? characterModel.AssociatedColor
                    : new Color(0.75f, 0.75f, 0.75f);

                damageView.StackMissValue(color, targetFilling);
            }
            else if (damage == 0) {
                var color = _sessionModel.PartyMembers.Count > 1
                    ? characterModel.AssociatedColor
                    : new Color(0.75f, 0.75f, 0.75f);

                _audioPlayer.PlayOneShot(_audioConfig.HitBlockedSfx.Name);
                damageView.StackBlockedValue(color, targetFilling);
            }
            else {
                var color = _sessionModel.PartyMembers.Count > 1
                    ? characterModel.AssociatedColor
                    : new Color(1f, 0f, 0f);

                _audioPlayer.PlayOneShot(_audioConfig.EnemyGettingDamagedSfx.Name);
                damageView.StackDamageValue(damage, color, targetFilling);
            }

            Model.TensionPoints += accuracy * MaxTensionPointsForHit;

            View.TensionPointsBar.SetValue(Model.RoundTensionPoints);
        }

        private void ApplyBleedingDamage(int enemyOrderId, CancellationToken cancellationToken) {
            var enemyModel = Model.Enemies.GetAtOrderId(enemyOrderId);
            var damage = Mathf.CeilToInt(enemyModel.MaxHealth * Random.Range(0.04f, 0.05f));

            var startFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            enemyModel.Health = Mathf.Max(enemyModel.Health - damage, 0);

            var targetFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            DamageView damageView;

            if (!View.DamageViews.TryGetAtFixedId(enemyOrderId, out damageView)) {
                damageView = View.SpawnDamageDisplayOnEnemyOrderId(enemyOrderId, startFilling, enemyOrderId);
            }

            damageView.StackDamageValue(damage, new Color32(192, 0, 0, 255), targetFilling, cancellationToken);
        }

        private int CalculateDamage(EncounterModel.CharacterModelWrapper wrapper, EnemyModel enemyModel, float accuracy) {
            var characterModel = wrapper.CharacterModel;

            var damage = (characterModel.GetTotalAttack() + 10) * accuracy;

            if (characterModel.Level >= enemyModel.Level) {
                damage *= Mathf.Clamp01(1f - 0.75f * (enemyModel.Level - characterModel.Level));
            }

            if (wrapper.StatusEffects.HasEffect(Effect.AttackUp)) {
                damage *= 1.3f;
            }

            damage -= enemyModel.Defense;

            var roundDamage = Mathf.RoundToInt(damage);
            if (roundDamage < 0) {
                roundDamage = 0;
            }

            return roundDamage;
        }
    }
}
