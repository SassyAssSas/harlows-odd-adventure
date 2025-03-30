using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class LeftHallwayRoomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private OpenShopEncounterInteraction _trashcan;

        [SerializeField]
        private GameObject _shop;

        private void Awake() {
            _camera.OnVictory += OnDefeatedCamera;
            _trashcan.OnVictory += OnDefeatedTrashcan;
        }

        private void OnDestroy() {
            _camera.OnVictory -= OnDefeatedCamera;
            _trashcan.OnVictory -= OnDefeatedTrashcan;
        }

        public override void Initialize() {
            _camera.gameObject.SetActive(!SessionModel.KilledLeftHallwayCamera);

            _trashcan.gameObject.SetActive(!SessionModel.KilledLeftHallwayTrashcan);
            _shop.SetActive(SessionModel.KilledLeftHallwayTrashcan);
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledLeftHallwayCamera = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledLeftHallwayTrashcan = true;
        }
    }
}
