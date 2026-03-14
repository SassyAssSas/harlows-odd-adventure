using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "knock-out-chara-skill", menuName = "Project/Skills/Chara/Knock Out")]
    public class KnockOutSkill : Skill {
        [field: Header("Enemy targeted")]
        [field: SerializeField]
        public SoundConfig EffectSound { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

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
            private int targetId = 0;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, KnockOutSkill skill)
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectEnemyRoutine(confirmedSelection, selectedId, cancellationToken));

                if (confirmedSelection) {
                    targetId = selectedId.Value;
                }
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(Skill.EffectSound.Name);

                yield return Routine.WaitForSubroutine(View.SkillAnimateAndDespawnOnEnemyOrderIdRoutine(targetId, "knock-out", cancellationToken));

                var success = Random.value <= Skill.StatusEffectChance;
                var popup = View.SpawnEffectPopupOnEnemyOrderId(0, targetId);

                var damage = Mathf.RoundToInt(CharacterModel.Attack + 10); // It's intentional that we only use character's own attack instead of total

                DamageEnemy(targetId, damage, CharacterModel, cancellationToken: cancellationToken);

                if (success) {
                    yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill.Icon, cancellationToken));

                    var turns = Random.Range(Skill.StatusEffect.MinLastsTurns, Skill.StatusEffect.MaxLastsTurns + 1);

                    var enemyModel = Model.Enemies.GetAtOrderId(targetId);
                    
                    enemyModel.StatusEffects.Add(Skill.StatusEffect, turns);

                    View.EffectIconViews.GetAtOrderId(targetId)
                                        .Reinitialize(enemyModel.StatusEffects);
                }
                else {
                    yield return Routine.WaitForSubroutine(popup.StackNoEffectRoutine(cancellationToken));
                }

                yield return Routine.WaitForSeconds(1f, cancellationToken);

                yield return Routine.WaitForSubroutine(DisappearDeadEnemiesRoutine());

                Routine.Run(View.AnimateAndDespawnAllDamageDisplaysRoutine());
                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }
        }
    }
}
