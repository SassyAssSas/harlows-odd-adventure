using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class KitchenRoomRoot : RoomRoot {
        [SerializeField]
        private PartyMemberInteraction _charaInteraction;

        public override void Initialize() {
            _charaInteraction.gameObject.SetActive(!SessionModel.PartyMembers.Any(m => m.Config == _charaInteraction.Character));
            _charaInteraction.Interacted = SessionModel.TalkedToChara;
        }
    }
}
