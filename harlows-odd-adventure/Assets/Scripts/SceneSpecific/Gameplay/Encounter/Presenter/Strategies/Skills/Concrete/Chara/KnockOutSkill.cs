using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "knock-out-chara-skill", menuName = "Project/Skills/Chara/Knock Out")]
    public class KnockOutSkill : Skill {
        [SerializeField]
        private StatusEffectConfig _statusEffect;

        [SerializeField]
        private float _damageMultiplier;

        [SerializeField]
        private float _statusEffectChance;

        [SerializeField]
        private Sprite _effectPopup;

        [SerializeField]
        private SoundConfig _sound;

        public override SkillStrategy CreateStrategy(
            EncounterView view,
            EncounterModel model,
            SessionModel sessionModel,
            CharacterModel characterModel,
            AudioPlayer audioPlayer,
            EncounterAudioConfig audioConfig
        ) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<KnockOutSkill> {
            private int targetEnemyFixedId = 0;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, KnockOutSkill skill)
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectEnemyFixedIdRoutine(confirmedSelection, selectedId, cancellationToken));

                if (confirmedSelection) {
                    targetEnemyFixedId = selectedId.Value;
                }
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(Skill._sound.Name);

                yield return Routine.WaitForSubroutine(View.SkillAnimateAndDespawnOnEnemyFixedIdRoutine(targetEnemyFixedId, "knock-out", cancellationToken));

                var enemyModel = Model.Enemies.GetAtFixedId(targetEnemyFixedId);
                var popup = View.SpawnEffectPopupOnEnemyFixedId(targetEnemyFixedId, targetEnemyFixedId);

                if (enemyModel.Level > CharacterModel.Level) {
                    yield return Routine.WaitForSubroutine(popup.StackDeflectedRoutine(cancellationToken));
                }
                else {
                    var damage = Mathf.RoundToInt((CharacterModel.Attack + 10) * Skill._damageMultiplier) ; // It's intentional that we only use character's own attack instead of total

                    DamageEnemyAtFixedId(targetEnemyFixedId, damage, CharacterModel, cancellationToken: cancellationToken);

                    if (RandomEx.Roll(Skill._statusEffectChance)) {
                        yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill._effectPopup, cancellationToken));

                        var turns = Random.Range(Skill._statusEffect.MinLastsTurns, Skill._statusEffect.MaxLastsTurns + 1);

                        enemyModel.StatusEffects.Add(Skill._statusEffect, turns);

                        View.EffectIconViews.GetAtFixedId(targetEnemyFixedId)
                                            .Reinitialize(enemyModel.StatusEffects);
                    }
                    else {
                        yield return Routine.WaitForSubroutine(popup.StackNoEffectRoutine(cancellationToken));
                    }
                }

                yield return Routine.WaitForSeconds(1f, cancellationToken);

                yield return Routine.WaitForSubroutine(DisappearDeadEnemiesRoutine());

                Routine.Run(View.AnimateAndDespawnAllDamageDisplaysRoutine());
                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }
        }
    }
}
