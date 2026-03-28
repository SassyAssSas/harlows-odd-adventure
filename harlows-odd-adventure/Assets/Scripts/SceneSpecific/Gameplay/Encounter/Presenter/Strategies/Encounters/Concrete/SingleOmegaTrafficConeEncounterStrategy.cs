using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New SingleOmegaTrafficConeEncounterStrategy", menuName = "Project/Encounters/Single OMEGA Traffic Cone")]
    public class SingleOmegaTrafficConeEncounterStrategy : DefaultEncounterStrategy {
        public override bool AllowFlee() {
            // The player has to survive at least two turns
            // Guaranteed to be able to flee after attempting to flee twice
            if (SessionModel.PartyMembers.Count < 3) {
                if (SessionModel.PartyMembers.Any(m => m.Level >= 12) || SessionModel.TalkedToAsriel || SessionModel.KilledLobbyTrashcan) {
                    return base.AllowFlee();
                }
                else {
                    return Model.FleeAttempts > 10;
                }
            }
            else {
                return base.AllowFlee();
            }
        }
    }
}
