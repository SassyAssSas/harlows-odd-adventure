using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "precise-cut", menuName = "Project/Skills/Chara/Precise Cut")]
    public class PreciseCutSkill : Skill {
        [SerializeField]
        private StatusEffectConfig _statusEffect;

        [SerializeField]
        private float _statusEffectChance;

        [SerializeField]
        private SoundConfig _sound;

        [SerializeField]
        private Sprite _effectPopup;

        [SerializeField]
        private float _effectPopupSpawnDelaySeconds = 0.5f;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<PreciseCutSkill> {
            private int targetFixedId;
            
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, PreciseCutSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(Skill._sound.Name);

                yield return Routine.WaitForSubroutine(View.SkillAnimateAndDespawnOnEnemyFixedIdRoutine(targetFixedId, "precise-cut", cancellationToken));

                yield return Routine.WaitForSeconds(Skill._effectPopupSpawnDelaySeconds, cancellationToken);

                var popup = View.SpawnEffectPopupOnEnemyFixedId(0, targetFixedId);
                var enemyModel = Model.Enemies.GetAtFixedId(targetFixedId);



                if (RandomEx.Roll(Skill._statusEffectChance)) {
                 

                    enemyModel.StatusEffects.Add(Skill._statusEffect);
                    View.EffectIconViews.GetAtFixedId(targetFixedId).Reinitialize(enemyModel.StatusEffects);
                    
                    yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill._effectPopup, cancellationToken));
                }
                else {
                    yield return Routine.WaitForSubroutine(popup.StackNoEffectRoutine(cancellationToken));
                }
                
                yield return Routine.WaitForSeconds(1f, cancellationToken);

                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectEnemyFixedIdRoutine(confirmedSelection, selectedId, cancellationToken));

                if (confirmedSelection) {
                    targetFixedId = selectedId.Value;
                }
            }
        }
    }
}
