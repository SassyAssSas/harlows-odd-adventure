using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New SingleOmegaTrafficConeEncounterStrategy", menuName = "Project/Encounters/Single OMEGA Traffic Cone")]
    public class SingleOmegaTrafficConeEncounterStrategy : DefaultEncounterStrategy {
        [SerializeField, TextArea(2, 3)]
        private string _badFeelingFirstText;

        [SerializeField, TextArea(2, 3)]
        private string _badFeelingFlavorText;

        public override bool AllowFlee() {
            if (SessionModel.PartyMembers.Count < 3) {
                return SessionModel.PartyMembers.Any(m => m.Level >= 12) || SessionModel.TalkedToAsriel || SessionModel.KilledLobbyTrashcan
                    ? base.AllowFlee()
                    : false;
            }
            else {
                return base.AllowFlee();
            }
        }

        public override string GetFirstText() {
            return IsFleeable()
                ? base.GetFirstText()
                : _badFeelingFirstText;
        }

        public override string GetFlavorText() {
            return IsFleeable()
               ? base.GetFlavorText()
               : _badFeelingFlavorText;
        }

        private bool IsFleeable() {
            if (SessionModel.PartyMembers.Count < 3) {
                return SessionModel.PartyMembers.Any(m => m.Level >= 12) || SessionModel.TalkedToAsriel || SessionModel.KilledLobbyTrashcan;
            }
            else {
                return false;
            }
        }
    }
}
