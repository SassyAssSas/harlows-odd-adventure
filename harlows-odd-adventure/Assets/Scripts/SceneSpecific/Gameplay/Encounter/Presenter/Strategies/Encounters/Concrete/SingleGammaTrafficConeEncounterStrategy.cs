using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class SingleGammaTrafficConeEncounterStrategy : DefaultEncounterStrategy {
        public override bool AllowFlee() {
            if (SessionModel.PartyMembers.Count == 1 && Model.FleeAttempts >= 2) {
                return true;
            }
            else {
                return base.AllowFlee();
            }
        }
    }
}
