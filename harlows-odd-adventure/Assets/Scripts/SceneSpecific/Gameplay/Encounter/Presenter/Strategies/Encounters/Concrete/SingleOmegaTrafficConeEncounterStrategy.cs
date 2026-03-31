using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New SingleOmegaTrafficConeEncounterStrategy", menuName = "Project/Encounters/Single OMEGA Traffic Cone")]
    public class SingleOmegaTrafficConeEncounterStrategy : DefaultEncounterStrategy {
        [SerializeField]
        private int _fleeAbilityMinLevel;

        [SerializeField, TextArea(2, 3)]
        private string _badFeelingFirstText;

        [SerializeField, TextArea(2, 3)]
        private string _badFeelingFlavorText;

        [SerializeField, TextArea(2, 3)]
        private string _distractedText;

        public override bool AllowFlee() {
            if (IsFleeingGuaranteedThisTurn()) {
                return true;
            }

            if (IsGuardCone()) {
                if (SessionModel.PartyMembers.Any(m => m.Level >= _fleeAbilityMinLevel)) {
                    if (Model.FleeAttempts > 0) {
                        return true;
                    }
                    else {
                        return base.AllowFlee();
                    }
                }

                return false;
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
            return IsGuardCone()
               ? IsFleeable()
                    ? _distractedText
                    : _badFeelingFlavorText
               : base.GetFlavorText();
        }

        private bool IsFleeable() {
            if (IsGuardCone()) {
                return SessionModel.PartyMembers.Any(m => m.Level >= _fleeAbilityMinLevel);
            }
            else {
                return false;
            }
        }

        private bool IsGuardCone() {
            return SessionModel.PartyMembers.Count < 3 &&
                   !SessionModel.TalkedToAsriel &&
                   !SessionModel.KilledLobbyTrashcan;
        }
    }
}
