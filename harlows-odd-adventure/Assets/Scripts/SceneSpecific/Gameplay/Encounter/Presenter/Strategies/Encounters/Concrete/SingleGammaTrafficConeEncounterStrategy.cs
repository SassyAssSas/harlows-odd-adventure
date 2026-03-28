using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New SingleGammaTrafficConeEncounterStrategy", menuName = "Project/Encounters/Single GAMMA Traffic Cone")]
    public class SingleGammaTrafficConeEncounterStrategy : DefaultEncounterStrategy {
        public override bool AllowFlee() {
            if (SessionModel.PartyMembers.Count == 1 && SessionModel.TalkedToChara) {
                return Model.FleeAttempts switch {
                    < 1 => false,   // The player has to survive at least one turn

                    >= 1 => SessionModel.PartyMembers[0].Level > 3
                        ? true   // If Harlow's level is high enough, he may flee
                        : false, // Low leveled Harlow won't survive this
                };
            }
            else {
                return base.AllowFlee();
            }
        }
    }
}
