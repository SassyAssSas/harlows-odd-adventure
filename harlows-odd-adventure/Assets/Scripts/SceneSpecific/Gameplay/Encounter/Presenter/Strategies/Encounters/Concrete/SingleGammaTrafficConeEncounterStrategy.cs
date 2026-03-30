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

        public override bool AllowFlee() {
            if (SessionModel.PartyMembers.Count == 1 && SessionModel.TalkedToChara) {
                return SessionModel.PartyMembers[0].Level >= _fleeAbilityMinLevel && base.AllowFlee();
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
            if (SessionModel.PartyMembers.Count == 1 && SessionModel.TalkedToChara) {
                return SessionModel.PartyMembers[0].Level >= _fleeAbilityMinLevel;
            }

            return true;
        }
    }
}
