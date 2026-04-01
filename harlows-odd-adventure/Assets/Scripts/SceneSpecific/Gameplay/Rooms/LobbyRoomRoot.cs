using System.Linq;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class LobbyRoomRoot : RoomRoot {
        [SerializeField]
        private RoomExit _maleRestroomExit;

        [SerializeField]
        private PartyMemberInteraction _asriel;

        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private OpenShopEncounterInteraction _trashcan;

        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private float _asrielGuardConeWalkedDistanceThreshold;

        private EncounterStarter _encounterStarter;

        [Inject]
        private void Construct(EncounterStarter encounterStarter) {
            _encounterStarter = encounterStarter;
        }

        private void Awake() {
            _asriel.OnFirstInteractionComplete += OnAsrielFirstInteraction;
            _asriel.OnRecruitSuccess += OnReqruitedAsriel;
            _camera.OnVictory += OnDefeatedCamera;
            _trashcan.OnVictory += OnDefeatedTrashcan;
        }

        private void OnDestroy() {
            _asriel.OnFirstInteractionComplete -= OnAsrielFirstInteraction;
            _asriel.OnRecruitSuccess -= OnReqruitedAsriel;
            _camera.OnVictory -= OnDefeatedCamera;
            _trashcan.OnVictory -= OnDefeatedTrashcan;
        }

        public override void Initialize() {
            var hasAsriel = SessionModel.PartyMembers.Any(m => m.Config == _asriel.Character);

            _asriel.gameObject.SetActive(!hasAsriel);
            _asriel.Interacted = SessionModel.TalkedToAsriel;

            _maleRestroomExit.gameObject.SetActive(hasAsriel);
            
            _camera.gameObject.SetActive(!SessionModel.KilledLobbyCamera);

            _trashcan.gameObject.SetActive(!SessionModel.KilledLobbyTrashcan);
            _shop.SetActive(SessionModel.KilledLobbyTrashcan);

            if (!(SessionModel.TalkedToAsriel || SessionModel.KilledLobbyTrashcan)) {
                _encounterStarter.SetDistanceThreshold(_asrielGuardConeWalkedDistanceThreshold);
            }
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledLobbyCamera = true;
            sender.gameObject.SetActive(false);
        }

        private void OnDefeatedTrashcan(OpenShopEncounterInteraction sender) {
            SessionModel.KilledLobbyTrashcan = true;
        }

        private void OnAsrielFirstInteraction(PartyMemberInteraction sender) {
            SessionModel.TalkedToAsriel = true;
        }

        private void OnReqruitedAsriel(PartyMemberInteraction sender) {
            _maleRestroomExit.gameObject.SetActive(true);
        }
    }
}
