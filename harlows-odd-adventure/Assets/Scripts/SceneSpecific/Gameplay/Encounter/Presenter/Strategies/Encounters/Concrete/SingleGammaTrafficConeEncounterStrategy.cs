using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New SingleGammaTrafficConeEncounterStrategy", menuName = "Project/Encounters/Single GAMMA Traffic Cone")]
    public class SingleGammaTrafficConeEncounterStrategy : DefaultEncounterStrategy {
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
                if (SessionModel.PartyMembers[0].Level >= _fleeAbilityMinLevel) {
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
                return SessionModel.PartyMembers[0].Level >= _fleeAbilityMinLevel;
            }

            return true;
        }

        private bool IsGuardCone() => SessionModel.PartyMembers.Count == 1 && SessionModel.TalkedToChara;
    }
}
