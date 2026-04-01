using UnityEngine;
using UnityEngine.InputSystem;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class PersistentGameplayDebugger : MonoBehaviour {
        [SerializeField]
        private SoundConfig _sound;

        private InputService input;

        private AudioPlayer _audioPlayer;
        private EncounterStarter _encounterStarter;
        private TextNotificationView _textNotificationView;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, TextNotificationView textNotificationView, EncounterStarter encounterStarter) {
            _encounterStarter = encounterStarter;
            _audioPlayer = audioPlayer;
            _textNotificationView = textNotificationView;
        }

        public void Awake() {
            input = new();
            input.Development.ToggleEncounters.performed += OnToggleEncountersButtonPressed;
        }

        public void OnEnable() {
            input.Enable();
        }

        public void OnDisable() {
            input.Disable();
        }

        public void OnDestroy() {
            input.Development.ToggleEncounters.performed -= OnToggleEncountersButtonPressed;

            input.Disable();
            input.Dispose();
        }

        public void OnToggleEncountersButtonPressed(InputAction.CallbackContext context) {
            _audioPlayer.PlayOneShot(_sound.Name);
            _encounterStarter.EnableEncounters = !_encounterStarter.EnableEncounters;

            var status = _encounterStarter.EnableEncounters
                ? "<color=#00FF00>ENABLED</color>"
                : "<color=#FF0000>DISABLED</color>";

            Routine.Run(_textNotificationView.ShowRoutine($"DEBUG - ENCOUNTERS: {status}"));
        }
    }
}
