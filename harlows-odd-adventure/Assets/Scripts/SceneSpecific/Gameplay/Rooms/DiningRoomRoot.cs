using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class DiningRoomRoot : RoomRoot {
        [SerializeField]
        private GameObject _firstTrafficCone;

        [SerializeField]
        private GameObject _trashcan;

        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private BoxInteraction _toySpearBoxInteraction;

        [SerializeField]
        private BoxInteraction _jamburgersBoxInteraction;

        private void Awake() {
            _toySpearBoxInteraction.OnOpened += OnToySpearBoxOpened;
            _jamburgersBoxInteraction.OnOpened += OnJambuegersBoxOpened;
        }

        private void OnDestroy() {
            _toySpearBoxInteraction.OnOpened -= OnToySpearBoxOpened;
            _jamburgersBoxInteraction.OnOpened -= OnJambuegersBoxOpened;
        }

        public override void Initialize() {
            _firstTrafficCone.SetActive(!SessionModel.KilledStageTrafficCone);

            _trashcan.SetActive(!SessionModel.KilledDiningRoomTrashcan);
            _shop.SetActive(SessionModel.KilledDiningRoomTrashcan);
        }

        private void OnToySpearBoxOpened(BoxInteraction sender) {
            SessionModel.WasToySpearBoxOpened = true;
        }

        private void OnJambuegersBoxOpened(BoxInteraction sender) {
            SessionModel.WasJamburgersBoxOpened = true;
        }
    }
}
