using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "rage-bait-harlow-skill", menuName = "Project/Skills/Harlow/Rage Bait")]
    public class RageBaitSkill : Skill {
        [SerializeField]
        private DialogueLine[] _insults;

        [SerializeField]
        private StatusEffectConfig _statusEffect;

        [SerializeField]
        private Sprite _effectPopup;

        [SerializeField]
        private float _statusEffectChance;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        private class Strategy : SkillStrategy<RageBaitSkill> {
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, RageBaitSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                // TODO: Remake enemy specific insults
                /* 
                var insultId = Random.Range(0, Skill._insults.Length + Model.Encounter.HarlowInsults.Length);
                var insult = insultId < Skill._insults.Length
                    ? Skill._insults[insultId]
                    : Model.Encounter.HarlowInsults[insultId - Skill._insults.Length];
                */
                var insult = Skill._insults[Random.Range(0, Skill._insults.Length)];

                yield return Routine.WaitForSubroutine(View.Textbox.DisplayLineRoutine(insult, false, cancellationToken));

                var awaiters = new List<RoutineAwaiter>();

                var success = RandomEx.Roll(Skill._statusEffectChance);
                var turns = Random.Range(Skill._statusEffect.MinLastsTurns, Skill._statusEffect.MaxLastsTurns + 1);

                foreach (var enemy in Model.Enemies) {
                    var popup = View.SpawnEffectPopupOnEnemyFixedId(enemy.FixedId, enemy.FixedId);

                    if (enemy.Item.IsImmuneToSkill(Skill)) {
                        awaiters.Add(Routine.Run(popup.StackImmuneRoutine(cancellationToken)));
                    }
                    else if (success) {
                        awaiters.Add(Routine.Run(popup.StackEffectRoutine(Skill._effectPopup, cancellationToken)));

                        Model.Enemies.GetAtFixedId(enemy.FixedId)
                                     .StatusEffects
                                     .Add(Skill._statusEffect, turns);

                        View.EffectIconViews.GetAtFixedId(enemy.FixedId)
                                            .Reinitialize(enemy.Item.StatusEffects);
                    }
                    else {
                        awaiters.Add(Routine.Run(popup.StackNoEffectRoutine(cancellationToken)));
                    }
                }

                yield return Routine.WaitForAll(awaiters);

                yield return Routine.WaitForSeconds(0.25f);

                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                confirmedSelection.Value = true;

                yield break;
            }
        }
    }
}
