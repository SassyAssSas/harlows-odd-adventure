using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class RightVentRoomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private GameObject _susTrigger;

        [SerializeField]
        private GameObject _regretTrigger;

        public override void Initialize() {
            _camera.gameObject.SetActive(!SessionModel.KilledMenRestroomCamera);
            
        }

        private void Awake() {
            _camera.OnVictory += OnDefeatedCamera;
        }

        private void OnDestroy() {
            _camera.OnVictory -= OnDefeatedCamera;
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledMenRestroomCamera = true;
        }
    }
}
