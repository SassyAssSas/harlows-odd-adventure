using System.Linq;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class KitchenRoomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private OpenShopEncounterInteraction _trashcan;

        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private PartyMemberInteraction _chara;

        [SerializeField]
        private float _firstWalkDistanceThreshold = 40f;

        private EncounterStarter _encounterStarter;

        [Inject]
        private void Construct(EncounterStarter encounterStarter) {
            _encounterStarter = encounterStarter;
        }

        private void Awake() {
            _chara.OnFirstInteractionComplete += OnCharaFirstInteraction;
            _camera.OnVictory += OnDefeatedCamera;
            _trashcan.OnVictory += OnDefeatedTrashcan;
        }

        private void OnDestroy() {
            _chara.OnFirstInteractionComplete -= OnCharaFirstInteraction;
            _camera.OnVictory -= OnDefeatedCamera;
            _trashcan.OnVictory -= OnDefeatedTrashcan;
        }

        public override void Initialize() {
            _chara.gameObject.SetActive(!SessionModel.PartyMembers.Any(m => m.Config == _chara.Character));
            _chara.Interacted = SessionModel.TalkedToChara;

            _camera.gameObject.SetActive(!SessionModel.KilledKitchenCamera);

            _trashcan.gameObject.SetActive(!SessionModel.KilledKitchenTrashcan);
            _shop.SetActive(SessionModel.KilledKitchenTrashcan);

            _encounterStarter.SetDistanceThreshold(_firstWalkDistanceThreshold);
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledKitchenCamera = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledKitchenTrashcan = true;
        }

        private void OnCharaFirstInteraction(PartyMemberInteraction sender) {
            SessionModel.TalkedToChara = true;
        }
    }
}
