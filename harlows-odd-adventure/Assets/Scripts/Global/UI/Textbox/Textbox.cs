using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow {
    public class Textbox : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;
        public AudioPlayer AudioPlayer => _audioPlayer;

        [SerializeField]
        private TextboxText _textboxText;
        public TextboxText Text => _textboxText;

        [SerializeField]
        private TextboxButtons _textboxButtons;
        public TextboxButtons Buttons => _textboxButtons;

        [SerializeField]
        private GridButtonSelector _gridButtons;
        public GridButtonSelector GridButtons => _gridButtons;

        private InputService input;
        protected InputService Input => input;

        protected const float ThirtyFPSDeltaTime = 1f / 30f;

        protected virtual void Awake() {
            input = new();
            input.Enable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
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

                yield return Routine.WaitForFixedUpdate();

                yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame, PlayerLoopTiming.FixedUpdate, cancellationToken);

                if (line.HasSound) {
                    _audioPlayer.Stop(line.Sound.Name);
                }
            }

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }

            _textboxText.gameObject.SetActive(false);
        }

        public IEnumerator<Routine> DisplayLineRoutine(DialogueLine line, CancellationToken cancellationToken = default, bool adjustBackgroundMusicVolume = true, bool skippable = true, bool hideTextAfterwards = true) {
            _textboxText.gameObject.SetActive(true);

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());
            }

            yield return Routine.WaitForSubroutine(TypeLineWithSound(line, cancellationToken, skippable));

            yield return Routine.WaitForFixedUpdate();

            yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame, PlayerLoopTiming.FixedUpdate, cancellationToken);

            if (line.HasSound) {
                _audioPlayer.Stop(line.Sound.Name);
            }

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }

            if (hideTextAfterwards) {
                _textboxText.gameObject.SetActive(false);
            }
        }
        
        public IEnumerator<Routine> DisplayQuestionRoutine(DialogueQuestion question, HeapContainer<int> selectedId, CancellationToken cancellationToken = default, Func<int, CustomSound> customSounds = null) {
            _textboxText.gameObject.SetActive(true);
            _textboxText.SetNarrationText(question.Text);

            var gridCustomSounds = new Func<Vector2Int, CustomSound>((gridPosition) => customSounds?.Invoke(gridPosition.x));

            var selectedIdVector = new HeapContainer<Vector2Int>();

            var page = new TextboxPage();
            page[0, question.ButtonsRowId] = question.OptionA;
            page[1, question.ButtonsRowId] = question.OptionB;

            yield return Routine.WaitForSubroutine(_textboxButtons.SelectButtonRoutine(new HeapContainer<bool>(), selectedIdVector, PageMode.Horizontal, cancellationToken, false, gridCustomSounds, page));

            selectedId.Value = selectedIdVector.Value.x;

            _textboxText.gameObject.SetActive(false);
        }

        public IEnumerator<Routine> SelectGridButtonRoutine(
            HeapContainer<bool> confirmedSelection,
            HeapContainer<int> selectedContentId,
            CancellationToken cancellationToken = default,
            Action<int, int> onButtonSwitch = null,
            Func<int, bool> blockSelectionCondition = null,
            bool canBeCancelled = true,
            bool hideMarkerAfterSelection = true
        ) {
            _gridButtons.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_gridButtons.SelectButtonRoutine(confirmedSelection, selectedContentId, cancellationToken, onButtonSwitch, blockSelectionCondition, canBeCancelled, hideMarkerAfterSelection));

            _gridButtons.gameObject.SetActive(false);
        }

        public IEnumerator<Routine> SelectButtonRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<Vector2Int> selectedId, PageMode pageMode, CancellationToken cancellationToken = default, bool canBeCancelled = true, params TextboxPage[] pages) {
            yield return Routine.WaitForSubroutine(_textboxButtons.SelectButtonRoutine(confirmedSelection, selectedId, pageMode, cancellationToken, canBeCancelled, null, pages));
        }

        protected IEnumerator<Routine> TypeLineWithSound(DialogueLine line, CancellationToken cancellationToken, bool skippable) {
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