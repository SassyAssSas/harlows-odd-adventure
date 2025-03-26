using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "knock-out", menuName = "Project/Skills/Knock Out")]
    public class KnockOutSkill : Skill {
        [field: Header("Enemy targeted")]
        [field: SerializeField]
        public SoundConfig EffectSound { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public float MinDamage { get; private set; }

        [field: SerializeField]
        public float MaxDamage { get; private set; }

        protected override void OnValidate() {
            base.OnValidate();

            if (MinDamage < 0) {
                MinDamage = 0;
            }

            if (MaxDamage < MinDamage) {
                MaxDamage = MinDamage;
            }
        }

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

                yield return Routine.WaitForSubroutine(View.SkillAnimateAndDespawnOnEnemyOrderIdRoutine(0, targetId, "knock-out", cancellationToken));

                var success = Random.value <= Skill.StatusEffectChance;
                var popup = View.SpawnEffectPopupOnEnemyOrderId(0, targetId);

                DamageEnemy(targetId, CharacterModel, cancellationToken);

                if (success) {
                    yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill.Icon, cancellationToken));

                    var turns = Random.Range(Skill.StatusEffect.MinLastsTurns, Skill.StatusEffect.MaxLastsTurns + 1);
                    Model.Enemies.GetAtOrderId(targetId).StatusEffects.Add(Skill.StatusEffect, turns);
                }
                else {
                    yield return Routine.WaitForSubroutine(popup.StackNoEffectRoutine(cancellationToken));
                }

                yield return Routine.WaitForSeconds(1f);

                yield return Routine.WaitForSubroutine(DisappearDeadEnemiesRoutine());

                Routine.Run(View.AnimateAndDespawnAllDamageDisplaysRoutine());
                Routine.Run(View.AnimateAndDespawnAllEffectPopups());
            }
        }
    }
}
