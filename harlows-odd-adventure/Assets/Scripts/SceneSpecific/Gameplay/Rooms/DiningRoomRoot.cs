using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class DiningRoomRoot : RoomRoot {
        [SerializeField]
        private GameObject _firstTrafficCone;

        [SerializeField]
        private GameObject _trashcan;

        [SerializeField]
        private GameObject _shop;

        public override void Initialize() {
            _firstTrafficCone.SetActive(!SessionModel.KilledStageTrafficCone);

            _trashcan.SetActive(!SessionModel.KilledDiningRoomTrashcan);
            _shop.SetActive(SessionModel.KilledDiningRoomTrashcan);
        }
    }
}
