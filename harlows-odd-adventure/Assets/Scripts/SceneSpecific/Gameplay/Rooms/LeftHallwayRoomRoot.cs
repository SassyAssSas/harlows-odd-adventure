using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class LeftHallwayRoomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private OpenShopEncounterInteraction _trashcan;

        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private OfficeDoorTrigger _officeDoorTrigger;

        [SerializeField]
        private GameObject _officeDoor;

        private void Awake() {
            _camera.OnVictory += OnDefeatedCamera;
            _trashcan.OnVictory += OnDefeatedTrashcan;
        }

        private void OnDestroy() {
            _camera.OnVictory -= OnDefeatedCamera;
            _trashcan.OnVictory -= OnDefeatedTrashcan;
        }

        public void Start() {
            _officeDoorTrigger.TryPerform();
        }

        public override void Initialize() {
            _camera.gameObject.SetActive(!SessionModel.KilledLeftHallwayCamera);

            _trashcan.gameObject.SetActive(!SessionModel.KilledLeftHallwayTrashcan);
            _shop.SetActive(SessionModel.KilledLeftHallwayTrashcan);

            var allCamerasDead = SessionModel.AreAllCamerasDead();

            _officeDoorTrigger.gameObject.SetActive(!allCamerasDead);
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledLeftHallwayCamera = true;
            sender.gameObject.SetActive(false);

            var allCamerasDead = SessionModel.AreAllCamerasDead();

            _officeDoorTrigger.gameObject.SetActive(!allCamerasDead);
            _officeDoor.SetActive(!allCamerasDead);
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledLeftHallwayTrashcan = true;
        }
    }
}
