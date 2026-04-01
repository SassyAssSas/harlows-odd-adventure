using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class MenRestroomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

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
