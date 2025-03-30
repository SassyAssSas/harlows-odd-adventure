using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class AsrielPartyInteraction : PartyMemberInteraction {
        [SerializeField]
        private KeyItem _requiredItem;

        [SerializeField]
        private bool _forceConditionFulfilled;

        protected override bool IsConditionFulfilled() {
            return SessionModel.KeyItems.Any(p => p.Item == _requiredItem) || _forceConditionFulfilled;
        }

        protected override void OnFirstInteractionFinished() {
            SessionModel.TalkedToChara = true;
        }
    }
}
