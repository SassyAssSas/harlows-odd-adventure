using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "throw-blood", menuName = "Project/Skills/Chara/Throw Blood")]
    public class ThrowBloodSkill : Skill {
        [Header("Health Cost")]
        [SerializeField, Min(0)]
        private int _minHealthCost;

        [SerializeField, Min(0)]
        private int _maxHealthCost;

        [Header("Effect")]
        [SerializeField]
        private Sprite _blindIcon;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _hurtSoundConfig;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<ThrowBloodSkill> {
            private int targetId = 0;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, ThrowBloodSkill skill) : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }
            
            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                var healthCost = Mathf.Min(Random.Range(Skill._minHealthCost, Skill._maxHealthCost + 1), CharacterModel.Health - 1);

                AudioPlayer.PlayOneShot(Skill._hurtSoundConfig.Name);
                CharacterModel.Health -= healthCost;
                View.Stats.UpdateContent();

                var enemyModel = Model.Enemies.GetAtOrderId(targetId);

                enemyModel.StatusEffects.Add(Skill.StatusEffect);
                View.EffectIconViews.GetAtOrderId(targetId).Reinitialize(enemyModel.StatusEffects);

                var popup = View.SpawnEffectPopupOnEnemyOrderId(0, targetId);

                yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill._blindIcon, cancellationToken));

                yield return Routine.WaitForSeconds(0.5f);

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
