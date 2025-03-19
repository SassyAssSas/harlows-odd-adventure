using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class CharaPartyInteraction : PartyMemberInteraction {
        [SerializeField]
        private bool _fulfilled;

        protected override bool IsConditionFulfilled() {
            return _fulfilled;
        }
    }
}
