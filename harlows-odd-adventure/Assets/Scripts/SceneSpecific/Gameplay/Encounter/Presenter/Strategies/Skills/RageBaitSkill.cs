using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "rage-bait-harlow-skill", menuName = "Project/Skills/Harlow/Rage Bait")]
    public class RageBaitSkill : Skill {
        [field: SerializeField]
        public SoundConfig EffectSound { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public DialogueLine[] Insults { get; private set; }

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        private class Strategy : SkillStrategy<RageBaitSkill> {
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, RageBaitSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                var insultId = Random.Range(0, Skill.Insults.Length + Model.Encounter.HarlowInsults.Length);
                var insult = insultId < Skill.Insults.Length
                    ? Skill.Insults[insultId]
                    : Model.Encounter.HarlowInsults[insultId - Skill.Insults.Length];

                yield return Routine.WaitForSubroutine(View.Textbox.DisplayLineRoutine(insult, cancellationToken, adjustBackgroundMusicVolume: false));

                var awaiters = new List<RoutineAwaiter>();

                var success = Random.value <= Skill.StatusEffectChance;
                var turns = Random.Range(Skill.StatusEffect.MinLastsTurns, Skill.StatusEffect.MaxLastsTurns + 1);

                foreach (var enemy in Model.Enemies) {
                    var popup = View.SpawnEffectPopupOnEnemyOrderId(enemy.FixedId, enemy.OrderId);

                    if (enemy.Item.IsImmuneToSkill(Skill)) {
                        awaiters.Add(Routine.Run(popup.StackImmuneRoutine(cancellationToken)));
                    }
                    else if (success) {
                        awaiters.Add(Routine.Run(popup.StackEffectRoutine(Skill.Icon, cancellationToken)));

                        Model.Enemies.GetAtOrderId(enemy.OrderId)
                                     .StatusEffects
                                     .Add(Skill.StatusEffect, turns);

                        View.EffectIconViews.GetAtOrderId(enemy.OrderId)
                                            .Reinitialize(enemy.Item.StatusEffects);
                    }
                    else {
                        awaiters.Add(Routine.Run(popup.StackNoEffectRoutine(cancellationToken)));
                    }
                }

                yield return Routine.WaitForAll(awaiters);

                yield return Routine.WaitForSeconds(0.25f);

                Routine.Run(View.AnimateAndDespawnAllEffectPopups());
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                confirmedSelection.Value = true;

                yield break;
            }
        }
    }
}
