using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class ArcadeCornerRoomRoot : RoomRoot {
        [SerializeField]
        private BoxInteraction _knifeBox;

        public override void Initialize() {
            _knifeBox.gameObject.SetActive(SessionModel.TalkedToChara);

            _knifeBox.WasOpened = SessionModel.WasKnifeBoxOpened;
        }
    }
}
