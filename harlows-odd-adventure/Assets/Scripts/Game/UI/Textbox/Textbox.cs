using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEditor;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class Textbox : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private TextboxText _textboxText;

        [SerializeField]
        private TextboxButtons _textboxButtons;

        private InputService input;

        private const float ThirtyFPSDeltaTime = 1f / 30f;

        private void Awake() {
            input = new();
            input.Enable();
        }

        public void Show() {
            gameObject.SetActive(true);
        }

        public void Hide() {
            gameObject.SetActive(false);
        }

        public IEnumerator<Routine> PlayDialogue(Dialogue dialogue, CancellationToken cancellationToken = default, bool adjustBackgroundMusicVolume = true) {
            _textboxText.gameObject.SetActive(true);

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());
            }

            foreach (var line in dialogue.Lines) {
                yield return Routine.WaitForSubroutine(TypeLineWithSound(line, cancellationToken, true));

                yield return Routine.WaitForSecondsRealtime(ThirtyFPSDeltaTime);

                yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame);

                if (line.HasSound) {
                    _audioPlayer.Stop(line.Sound.Name);
                }
            }

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }

            _textboxText.gameObject.SetActive(false);
        }

        public IEnumerator<Routine> DisplayLineRoutine(DialogueLine line, CancellationToken cancellationToken = default, bool adjustBackgroundMusicVolume = true, bool skippable = true) {
            _textboxText.gameObject.SetActive(true);

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());
            }

            yield return Routine.WaitForSubroutine(TypeLineWithSound(line, cancellationToken, skippable));

            yield return Routine.WaitForSecondsRealtime(ThirtyFPSDeltaTime, cancellationToken);

            yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame, cancellationToken);

            if (line.HasSound) {
                _audioPlayer.Stop(line.Sound.Name);
            }

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }

            _textboxText.gameObject.SetActive(false);
        }
        
        public IEnumerator<Routine> DisplayQuestionRoutine(DialogueQuestion question, HeapContainer<int> selectedId, CancellationToken cancellationToken = default) {
            _textboxText.gameObject.SetActive(true);
            _textboxText.SetNarrationText(question.Text);

            var selectedIdVector = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(bl: question.OptionA, br: question.OptionB);

            yield return Routine.WaitForSubroutine(_textboxButtons.SelectButtonRoutine(new HeapContainer<bool>(), selectedIdVector, PageMode.Horizontal, cancellationToken, false, page));

            selectedId.Value = selectedIdVector.Value.x;

            _textboxText.gameObject.SetActive(false);
        }
        
        public IEnumerator<Routine> SelectButtonRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<Vector2Int> selectedId, PageMode pageMode, CancellationToken cancellationToken = default, bool canBeCancelled = true, params TextboxPage[] pages) {
            yield return Routine.WaitForSubroutine(_textboxButtons.SelectButtonRoutine(confirmedSelection, selectedId, pageMode, cancellationToken, canBeCancelled, pages));
        }

        private IEnumerator<Routine> TypeLineWithSound(DialogueLine line, CancellationToken cancellationToken, bool skippable) {
            if (line.HasSound) {
                if (line.SoundMode == SoundMode.Repeat) {
                    var onProgress = new Action<string>((delta) => {
                        if (delta.Any(c => c != ' ')) {
                            _audioPlayer.PlayOneShot(line.Sound.Name);
                        }
                    });

                    yield return line.Avatar != null
                        ? Routine.WaitForSubroutine(_textboxText.TypeCharacterTextRoutine(line.Avatar, line.Text, line.CharactersPerSecond, onProgress, skippable, cancellationToken))
                        : Routine.WaitForSubroutine(_textboxText.TypeNarrationTextRoutine(line.Text, line.CharactersPerSecond, onProgress, skippable, cancellationToken));
                }
                else if (line.SoundMode == SoundMode.Single) {
                    _audioPlayer.PlayOneShot(line.Sound.Name);

                    yield return line.Avatar != null
                        ? Routine.WaitForSubroutine(_textboxText.TypeCharacterTextRoutine(line.Avatar, line.Text, line.CharactersPerSecond, skippable: skippable, cancellationToken: cancellationToken))
                        : Routine.WaitForSubroutine(_textboxText.TypeNarrationTextRoutine(line.Text, line.CharactersPerSecond, skippable: skippable, cancellationToken: cancellationToken));
                }
            }
            else {
                yield return line.Avatar != null
                     ? Routine.WaitForSubroutine(_textboxText.TypeCharacterTextRoutine(line.Avatar, line.Text, line.CharactersPerSecond, skippable: skippable, cancellationToken: cancellationToken))
                     : Routine.WaitForSubroutine(_textboxText.TypeNarrationTextRoutine(line.Text, line.CharactersPerSecond, skippable: skippable, cancellationToken: cancellationToken));
            }
        }
    }
}