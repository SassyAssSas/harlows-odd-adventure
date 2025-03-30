using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class LobbyRoomRoot : RoomRoot {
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
            _camera.gameObject.SetActive(!SessionModel.KilledLobbyCamera);

            _trashcan.gameObject.SetActive(!SessionModel.KilledLobbyTrashcan);
            _shop.SetActive(SessionModel.KilledLobbyTrashcan);
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledLobbyCamera = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledLobbyTrashcan = true;
        }
    }
}
