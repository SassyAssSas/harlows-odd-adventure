using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class ArcadeCornerRoomRoot : RoomRoot {
        [SerializeField]
        private OpenShopEncounterInteraction _trashcan;

        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private BoxInteraction _knifeBox;

        private void Awake() {
            _trashcan.OnVictory += OnDefeatedTrashcan;
            _camera.OnVictory += OnDefeatedCamera;
            _knifeBox.OnOpened += OnOpenedKnifeBox;
        }

        private void OnDestroy() {
            _trashcan.OnVictory -= OnDefeatedTrashcan;
            _camera.OnVictory -= OnDefeatedCamera;
            _knifeBox.OnOpened -= OnOpenedKnifeBox;
        }

        public override void Initialize() {
            _knifeBox.gameObject.SetActive(SessionModel.TalkedToChara);
            _knifeBox.WasOpened = SessionModel.WasKnifeBoxOpened;

            _trashcan.gameObject.SetActive(!SessionModel.KilledArcadeCornerTrashcan);
            _shop.SetActive(SessionModel.KilledArcadeCornerTrashcan);

            _camera.gameObject.SetActive(!SessionModel.KilledArcadeCornerCamera);
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledArcadeCornerCamera = true;
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledArcadeCornerTrashcan = true;
        }

        private void OnOpenedKnifeBox(BoxInteraction boxInteraction) {
            SessionModel.WasToySpearBoxOpened = true;
        }
    }
}
