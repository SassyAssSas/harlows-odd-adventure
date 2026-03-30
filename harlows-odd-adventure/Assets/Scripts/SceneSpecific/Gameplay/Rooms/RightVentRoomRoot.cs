using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class RightVentRoomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private Trigger _susTrigger;

        [SerializeField]
        private Trigger _regretTriggers;
        
        [SerializeField]
        private OfficeDoorTrigger _officeDoorTrigger;

        [SerializeField]
        private GameObject _officeDoor;

        private void Awake() {
            _camera.OnVictory += OnDefeatedCamera;
            _susTrigger.OnPerformComplete += OnSusPerformed;
            _regretTriggers.OnPerformComplete += OnRegretPerformed;
        }

        public void Start() {
            _officeDoorTrigger.TryPerform();
        }

        private void OnDestroy() {
            _camera.OnVictory -= OnDefeatedCamera;
            _susTrigger.OnPerformComplete -= OnSusPerformed;
            _regretTriggers.OnPerformComplete -= OnRegretPerformed;
        }

        public override void Initialize() {
            _camera.gameObject.SetActive(!SessionModel.KilledRightVentCamera);

            _susTrigger.gameObject.SetActive(!SessionModel.HitRightVentSusTrigger);
            _regretTriggers.gameObject.SetActive(SessionModel.HitRightVentSusTrigger && !SessionModel.HitRightVentRegretTrigger);

            var allCamerasDead = SessionModel.AreAllCamerasDead();

            _officeDoorTrigger.gameObject.SetActive(!allCamerasDead);
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledRightVentCamera = true;

            var allCamerasDead = SessionModel.AreAllCamerasDead();

            _officeDoorTrigger.gameObject.SetActive(!allCamerasDead);
            _officeDoor.SetActive(!allCamerasDead);
        }

        private void OnSusPerformed(Trigger sender) {
            _susTrigger.gameObject.SetActive(false);
            SessionModel.HitRightVentSusTrigger = true;

            _regretTriggers.gameObject.SetActive(true);
        }

        private void OnRegretPerformed(Trigger sender) {
            _regretTriggers.gameObject.SetActive(false);
            SessionModel.HitRightVentRegretTrigger = true;
        }
    }
}
