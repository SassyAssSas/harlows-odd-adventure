using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class CharaPartyInteraction : PartyMemberInteraction {
        [SerializeField]
        private Equipment _requiredItem;

        [SerializeField]
        private bool _forceConditionFulfilled;

        protected override bool IsConditionFulfilled() {
            return SessionModel.EquipmentItems.Any(p => p.Item == _requiredItem) || _forceConditionFulfilled;
        }

        protected override void OnFirstInteractionFinished() {
            SessionModel.TalkedToChara = true;
        }
    }
}
