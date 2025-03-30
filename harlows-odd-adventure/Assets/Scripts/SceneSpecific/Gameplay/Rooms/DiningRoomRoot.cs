using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class DiningRoomRoot : RoomRoot {
        [SerializeField]
        private StageTrafficConeEncounterInteraction _stageTrafficCone;

        [SerializeField]
        private CameraEncounterInteraction _stageCamera;

        [SerializeField]
        private CameraEncounterInteraction _diningRoomCamera;

        [SerializeField]
        private OpenShopEncounterInteraction _trashcan;

        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private BoxInteraction _toySpearBoxInteraction;

        [SerializeField]
        private BoxInteraction _jamburgersBoxInteraction;

        private void Awake() {
            _toySpearBoxInteraction.OnOpened += OnToySpearBoxOpened;
            _jamburgersBoxInteraction.OnOpened += OnJambuegersBoxOpened;

            _stageTrafficCone.OnVictory += OnDefeatedStageTrafficCone;
            _stageCamera.OnVictory += OnDefeatedStageCamera;

            _diningRoomCamera.OnVictory += OnDefeatedDiningRoomCamera;
            _trashcan.OnVictory += OnDefeatedTrashcan;
        }

        private void OnDestroy() {
            _toySpearBoxInteraction.OnOpened -= OnToySpearBoxOpened;
            _jamburgersBoxInteraction.OnOpened -= OnJambuegersBoxOpened;

            _stageTrafficCone.OnVictory -= OnDefeatedStageTrafficCone;
            _stageCamera.OnVictory -= OnDefeatedStageCamera;

            _diningRoomCamera.OnVictory -= OnDefeatedDiningRoomCamera;
            _trashcan.OnVictory -= OnDefeatedTrashcan;
        }

        public override void Initialize() {
            _stageTrafficCone.gameObject.SetActive(!SessionModel.KilledStageTrafficCone);

            _trashcan.gameObject.SetActive(!SessionModel.KilledDiningRoomTrashcan);
            _shop.SetActive(SessionModel.KilledDiningRoomTrashcan);
        }

        private void OnDefeatedStageCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledStageCamera = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedStageTrafficCone(StageTrafficConeEncounterInteraction sender) {
            SessionModel.KilledStageTrafficCone = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedDiningRoomCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledDiningRoomCamera = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledDiningRoomTrashcan = true;
        }

        private void OnToySpearBoxOpened(BoxInteraction sender) {
            SessionModel.WasToySpearBoxOpened = true;
        }

        private void OnJambuegersBoxOpened(BoxInteraction sender) {
            SessionModel.WasJamburgersBoxOpened = true;
        }
    }
}
