using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class TextboxText : MonoBehaviour {
        [Header("Services")]
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [Header("UI")]
        [SerializeField]
        private Image _avatarDisplay;

        [SerializeField]
        private TextMeshProUGUI _narrationTextDisplay;

        [SerializeField]
        private TextMeshProUGUI _characterTextDisplay;

        [Header("Extras")]
        [SerializeField]
        private float _noSkipTimeAfterLineEndSeconds;

        [SerializeField]
        private float soundPerLetters;

        private InputService input;

        public bool IsPlayingDialogue { get; set; }

        private void Awake() {
            input = new();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public void EnableInput() {
            input.Enable();
        }

        public void DisableInput() {
            input.Disable();
        }

        public IEnumerator<Routine> PlayDialogueRoutine(Dialogue dialogue, CancellationToken cancellationToken = default) {
            if (IsPlayingDialogue) {
                throw new TextBoxBusyException("TextBox is already playing a dialogue.");
            }

            IsPlayingDialogue = true;

            EnableInput();

            foreach (var line in dialogue.Lines) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                yield return Routine.WaitForSubroutine(TypeDialogueLineRoutine(line, true, cancellationToken));
            }

            IsPlayingDialogue = false;

            DisableInput();
        }

        public IEnumerator<Routine> DisplayDialogueLineRoutine(DialogueLine line, bool awaitInput, CancellationToken cancellationToken = default) {
            EnableInput();

            yield return Routine.WaitForSubroutine(TypeDialogueLineRoutine(line, awaitInput, cancellationToken));

            DisableInput();
        }

        private IEnumerator<Routine> TypeDialogueLineRoutine(DialogueLine line, bool awaitInput, CancellationToken cancellationToken = default) {
            if (line.HasSound && line.SoundMode == SoundMode.Single) {
                _audioPlayer.PlayOneShot(line.Sound.Name);
            }

            if (line.Avatar != null) {
                _avatarDisplay.sprite = line.Avatar;
                _avatarDisplay.gameObject.SetActive(true);
            }

            var textDisplay = line.Avatar == null ? _narrationTextDisplay : _characterTextDisplay;
            textDisplay.gameObject.SetActive(true);

            var rightBound = 1f;

            var nextSoundBound = 2f;

            while (!cancellationToken.IsCancellationRequested && rightBound != line.Text.Length) {
                if (input.Player.X.inProgress) {
                    rightBound = line.Text.Length;
                }

                if (rightBound > nextSoundBound && line.HasSound && line.SoundMode == SoundMode.Repeat) {
                    _audioPlayer.PlayOneShot(line.Sound.Name);
                    nextSoundBound = rightBound + soundPerLetters;
                }

                rightBound = Mathf.Min(rightBound + Time.deltaTime * line.TextPlaybackSpeed, line.Text.Length);

                textDisplay.text = line.Text[0..(int)rightBound];

                yield return Routine.NextFrame();
            }

            yield return Routine.WaitForSeconds(_noSkipTimeAfterLineEndSeconds, cancellationToken);

            if (awaitInput) {
                yield return Routine.WaitForEvent<InputAction.CallbackContext>(
                    subscribe: (action) => input.Player.Z.started += action,
                    unsubscribe: (action) => input.Player.Z.started -= action,
                    cancellationToken: cancellationToken
                );
            }
            else {
                yield return Routine.WaitUntil(() => false, cancellationToken); // Waiting until cancellation is reqeusted
            }

            if (line.Sound != null && line.SoundMode == SoundMode.Single) {
                _audioPlayer.Stop(line.Sound.Name);
            }

            textDisplay.gameObject.SetActive(false);
            _avatarDisplay.gameObject.SetActive(false);
        }
    }
}
