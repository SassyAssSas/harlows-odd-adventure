using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "red-buster", menuName = "Project/Skills/Chara/Red Buster")]
    public class RedBusterSkill : Skill {
        [SerializeField]
        private float _damageMultiplier;

        [SerializeField]
        private SoundConfig _slashSound;

        [SerializeField]
        private SoundConfig _hitSound;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel,characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<RedBusterSkill> {
            private int targetFixedId;
            
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, RedBusterSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {

            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(Skill._hitSound.Name);

                var damage = Mathf.RoundToInt((CharacterModel.GetTotalAttack() + 10f) * Skill._damageMultiplier);

                DamageEnemyAtFixedId(targetFixedId, damage, CharacterModel, cancellationToken: cancellationToken);

                yield return Routine.WaitForSeconds(0.3f);

              //  yield return Routine.WaitForAll(View.SkillAnimateAndDespawnOnEnemyFixedIdRoutine(targetFixedId, "grenade", cancellationToken));

              //  yield return Routine.WaitForSeconds(0.5f);

                yield return Routine.WaitForSubroutine(DisappearDeadEnemiesRoutine());

                Routine.Run(View.AnimateAndDespawnAllDamageDisplaysRoutine());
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
