using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "precise-cut", menuName = "Project/Skills/Chara/Precise Cut")]
    public class PreciseCutSkill : Skill {
        [SerializeField]
        private Sprite _bleedingIcon;

        [SerializeField]
        private SoundConfig _sound;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<PreciseCutSkill> {
            private int targetId;
            
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, PreciseCutSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(Skill._sound.Name);

                yield return Routine.WaitForSubroutine(View.SkillAnimateAndDespawnOnEnemyOrderIdRoutine(targetId, "precise-cut", cancellationToken));

                var enemyModel = Model.Enemies.GetAtOrderId(targetId);

                enemyModel.StatusEffects.Add(Skill.StatusEffect);
                View.EffectIconViews.GetAtOrderId(targetId).Reinitialize(enemyModel.StatusEffects);

                var popup = View.SpawnEffectPopupOnEnemyOrderId(0, targetId);

                yield return Routine.WaitForSeconds(0.25f, cancellationToken);

                yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill._bleedingIcon, cancellationToken));

                yield return Routine.WaitForSeconds(1f, cancellationToken);

                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectEnemyRoutine(confirmedSelection, selectedId, cancellationToken));

                if (confirmedSelection) {
                    targetId = selectedId.Value;
                }
            }
        }
    }
}
