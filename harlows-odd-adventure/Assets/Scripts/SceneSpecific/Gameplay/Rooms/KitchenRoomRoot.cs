using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class KitchenRoomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private OpenShopEncounterInteraction _trashcan;

        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private PartyMemberInteraction _charaInteraction;

        private void Awake() {
            _camera.OnVictory += OnDefeatedCamera;
            _trashcan.OnVictory += OnDefeatedTrashcan;
        }

        private void OnDestroy() {
            _camera.OnVictory -= OnDefeatedCamera;
            _trashcan.OnVictory -= OnDefeatedTrashcan;
        }

        public override void Initialize() {
            _charaInteraction.gameObject.SetActive(!SessionModel.PartyMembers.Any(m => m.Config == _charaInteraction.Character));
            _charaInteraction.Interacted = SessionModel.TalkedToChara;

            _camera.gameObject.SetActive(!SessionModel.KilledKitchenCamera);

            _trashcan.gameObject.SetActive(!SessionModel.KilledKitchenTrashcan);
            _shop.SetActive(SessionModel.KilledKitchenTrashcan);
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledKitchenCamera = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledDiningRoomTrashcan = true;
        }
    }
}
