using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "mass-mystery-juice", menuName = "Project/Skills/Enemy/Trashcan/Mass Mystery Juice")]
    public class MassMysteryJuiceEnemySkillStrategy : EnemySkill {
        [SerializeField]
        private StatusEffectConfig _effect;

        [SerializeField]
        private SoundConfig _sound;

        public override EnemySkillStrategy CreateEnemySkillStrategy() {
            return new Strategy(this);
        }

        public class Strategy : EnemySkillStrategy {
            private MassMysteryJuiceEnemySkillStrategy _skill;

            public Strategy(MassMysteryJuiceEnemySkillStrategy skill) {
                _skill = skill;
            }

            protected override string GetUsageText() {
                return _skill.UsageText;
            }

            protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(_skill._sound.Name);

                var alivePartyMembersIds = Model.GetAlivePartyMembersIds();

                foreach (var id in alivePartyMembersIds) {
                    Model.PartyMembers[id].StatusEffects.Add(_skill._effect);
                }
                
                View.BottomInfoPanel.UpdatePartyMembersInformation();

                yield return Routine.WaitForSeconds(2.5f, cancellationToken);
            }

            protected override void SelectTargets() {
                
            }
        }
    }
}
