using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Windows;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(AudioSource))]
    public class TextBox : MonoBehaviour {
        [SerializeField]
        private Image _avatarDisplay;

        [SerializeField]
        private TextMeshProUGUI _narrationTextDisplay;

        [SerializeField]
        private TextMeshProUGUI _dialogueTextDisplay;

        private AudioSource _audioSource;

        private InputService input;

        public bool IsPlayingDialogue { get; set; }

        private void Awake() {
            input = new();

            _audioSource = GetComponent<AudioSource>();
        }

        public void EnableInput() {
            input.Enable();
        }

        public void DisableInput() {
            input.Disable();
        }

        public IEnumerator<Routine> PlayDialogue(Dialogue dialogue) {
            if (IsPlayingDialogue) {
                throw new TextBoxBusyException("TextBox is already playing a dialogue.");
            }

            yield return new Routine(PlayDialogueRoutine(dialogue));
        }

        private IEnumerator<Routine> PlayDialogueRoutine(Dialogue dialogue) {
            IsPlayingDialogue = true;
            gameObject.SetActive(true);
            EnableInput();

            foreach (var line in dialogue.Lines) {
                if (line.AudioClip != null) {
                    _audioSource.PlayOneShot(line.AudioClip);
                }

                if (line.Avatar != null) {
                    _avatarDisplay.sprite = line.Avatar;
                }

                var textDisplay = line.Avatar == null ? _narrationTextDisplay : _dialogueTextDisplay;

                var rightBound = 1f;

                while (rightBound != line.Text.Length) {
                    if (input.Player.X.inProgress) {
                        rightBound = line.Text.Length;
                    }

                    rightBound = Mathf.Min(rightBound + Time.deltaTime * line.TextPlaybackSpeed, line.Text.Length);

                    textDisplay.text = line.Text[0..(int)rightBound];

                    yield return Routine.NextFrame();
                }

                yield return Routine.WaitForSeconds(0.2f);

                yield return Routine.WaitForEvent<InputAction.CallbackContext>(
                    subscribe: (action) => input.Player.Z.started += action,
                    unsubscribe: (action) => input.Player.Z.started -= action
                );

                _audioSource.Stop();
            }

            IsPlayingDialogue = false;
            gameObject.SetActive(false);
            DisableInput();
        }
    }
}