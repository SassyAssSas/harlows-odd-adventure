using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class BoneZoneRoomRoot : RoomRoot {
        [SerializeField]
        private CameraEncounterInteraction _camera;

        [SerializeField]
        private DialogueInteraction _stickyNote;

        [SerializeField]
        private DialogueInteraction _stageEntranceDefaultInteraction;

        [SerializeField]
        private SansStageStealInteraction _stageEntranceStealInteraction;

        public override void Initialize() {
            _camera.gameObject.SetActive(!SessionModel.KilledBoneZoneCamera);

            _stageEntranceDefaultInteraction.gameObject.SetActive(!SessionModel.TalkedToAsriel || !SessionModel.InteractedBoneZoneStickyNote);

            _stageEntranceStealInteraction.gameObject.SetActive(!_stageEntranceDefaultInteraction.gameObject.activeInHierarchy);
            _stageEntranceStealInteraction.Interacted = SessionModel.InteractedBoneZoneStageSteal;

            _stickyNote.gameObject.SetActive(SessionModel.TalkedToAsriel);
        }

        private void Awake() {
            _camera.OnVictory += OnDefeatedCamera;
            _stickyNote.Performed += OnStickyNoteInteractionPerformed;
            _stageEntranceStealInteraction.ItemStolen += OnStageStealInteractionPerformed;
        }

        private void OnDestroy() {
            _camera.OnVictory -= OnDefeatedCamera;
            _stickyNote.Performed -= OnStickyNoteInteractionPerformed;
            _stageEntranceStealInteraction.ItemStolen -= OnStageStealInteractionPerformed;
        }

        private void OnDefeatedCamera(CameraEncounterInteraction sender) {
            SessionModel.KilledBoneZoneCamera = true;
        }

        private void OnStickyNoteInteractionPerformed(DialogueInteraction sender) {
            SessionModel.InteractedBoneZoneStickyNote = true;

            _stageEntranceDefaultInteraction.gameObject.SetActive(false);
            _stageEntranceStealInteraction.gameObject.SetActive(true);
        }

        private void OnStageStealInteractionPerformed(SansStageStealInteraction sender) {
            SessionModel.InteractedBoneZoneStageSteal = true;
        }
    }
}
