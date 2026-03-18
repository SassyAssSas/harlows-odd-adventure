using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "throw-blood", menuName = "Project/Skills/Chara/Throw Blood")]
    public class ThrowBloodSkill : Skill {
        [Header("Effect")]
        [SerializeField]
        private StatusEffectConfig _statusEffect;

        [SerializeField]
        private float _statusEffectChance;

        [SerializeField]
        private Sprite _effectPopup;

        [Header("Health Cost")]
        [SerializeField, Min(0f)]
        private float _minHealthCostPercentage;

        [SerializeField, Min(0f)]
        private float _maxHealthCostPercentage;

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
                TakeHealthCost();

                yield return Routine.WaitForSubroutine(AnimateSkillRoutine(cancellationToken));
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectEnemyRoutine(confirmedSelection, selectedId, cancellationToken));

                if (confirmedSelection) {
                    targetId = selectedId.Value;
                }
            }

            private void TakeHealthCost() {
                AudioPlayer.PlayOneShot(Skill._hurtSoundConfig.Name);

                var cost = Mathf.RoundToInt(CharacterModel.MaxHealth * Random.Range(Skill._minHealthCostPercentage, Skill._maxHealthCostPercentage));
                var clampedCost = Mathf.Min(cost, CharacterModel.Health - 1);

                CharacterModel.Health -= clampedCost;
                View.BottomInfoPanel.UpdateContent();
            }

            private IEnumerator<Routine> AnimateSkillRoutine(CancellationToken cancellationToken) {
                yield return Routine.WaitForSubroutine(View.SkillAnimateAndDespawnOnEnemyOrderIdRoutine(targetId, "throw-blood", cancellationToken));

                var popup = View.SpawnEffectPopupOnEnemyOrderId(0, targetId);

                if (RandomEx.Roll(Skill._statusEffectChance)) {
                    var enemyModel = Model.Enemies.GetAtOrderId(targetId);

                    enemyModel.StatusEffects.Add(Skill._statusEffect);
                    View.EffectIconViews.GetAtOrderId(targetId).Reinitialize(enemyModel.StatusEffects);

                    yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill._effectPopup, cancellationToken));
                }
                else {
                    yield return Routine.WaitForSubroutine(popup.StackNoEffectRoutine(cancellationToken));
                }
                
                yield return Routine.WaitForSeconds(1f, cancellationToken);

                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }
        }
    }
}
