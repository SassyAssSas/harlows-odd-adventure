using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "mystery-juice", menuName = "Project/Skills/Enemy/Trashcan/Mystery Juice")]
    public class MysteryJuiceEnemySkillStrategy : EnemySkill {
        [SerializeField]
        private StatusEffectConfig _effect;

        [SerializeField]
        private SoundConfig _sound;

        public override EnemySkillStrategy CreateEnemySkillStrategy() {
            return new Strategy(this);
        }

        public class Strategy : EnemySkillStrategy {
            private MysteryJuiceEnemySkillStrategy _skill;

            private int targetId;

            public Strategy(MysteryJuiceEnemySkillStrategy skill) {
                _skill = skill;
            }

            protected override string GetUsageText() {
                return _skill.UsageText.Replace("{target}", Model.PartyMembers[targetId].CharacterModel.Name);
            }

            protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(_skill._sound.Name);

                Model.PartyMembers[targetId].StatusEffects.Add(_skill._effect);
                View.BottomInfoPanel.UpdatePartyMembersInformation(); 

                yield return Routine.WaitForSeconds(2.5f, cancellationToken);
            }

            protected override void SelectTargets() {
                var alivePartyMembersIds = Model.GetAlivePartyMembersIds();
                var alivePartyMembersWithoutPosionEffectIds = alivePartyMembersIds.Where(i => !Model.PartyMembers[i].StatusEffects.HasEffect(Effect.Poisoned))
                                                                                  .ToArray();
                targetId = alivePartyMembersWithoutPosionEffectIds.Length > 0
                    ? alivePartyMembersWithoutPosionEffectIds[Random.Range(0, alivePartyMembersWithoutPosionEffectIds.Length)]
                    : alivePartyMembersIds[Random.Range(0, alivePartyMembersIds.Count)];
            }
        }
    }
}
