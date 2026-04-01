using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    public class Textbox : MonoBehaviour {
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

        private AudioPlayer _audioPlayer;
        public AudioPlayer AudioPlayer => _audioPlayer;

        private SettingsModel _settingsModel;
        protected SettingsModel SettingsModel => _settingsModel;

        protected const float ThirtyFPSDeltaTime = 1f / 30f;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, SettingsModel settingsModel) {
            _audioPlayer = audioPlayer;
            _settingsModel = settingsModel;
        }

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

        public IEnumerator<Routine> PlayDialogue(Dialogue dialogue, CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSubroutine(PlayDialogueInternalRoutine(dialogue, cancellationToken, dialogue.AnyLineHasVoiceDub && _settingsModel.TTSVoiceDubbing.Value));
        }

        public IEnumerator<Routine> PlayDialogue(Dialogue dialogue, bool adjustBackgroundMusicVolume, CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSubroutine(PlayDialogueInternalRoutine(dialogue, cancellationToken, adjustBackgroundMusicVolume));
        }

        public IEnumerator<Routine> DisplayLineRoutine(DialogueLine line, bool adjustBackgroundMusicVolume, CancellationToken cancellationToken = default, bool skippable = true, bool hideTextAfterwards = true, bool awaitInput = true) {
            yield return Routine.WaitForSubroutine(DisplayLineInternalRoutine(line, cancellationToken, adjustBackgroundMusicVolume, skippable, hideTextAfterwards, awaitInput));
        }

        public IEnumerator<Routine> DisplayLineRoutine(DialogueLine line, CancellationToken cancellationToken = default, bool skippable = true, bool hideTextAfterwards = true, bool awaitInput = true) {
            yield return Routine.WaitForSubroutine(DisplayLineInternalRoutine(line, cancellationToken, line.TextLine.HasVoiceDub && _settingsModel.TTSVoiceDubbing.Value, skippable, hideTextAfterwards, awaitInput));
        }

        public IEnumerator<Routine> DisplayQuestionRoutine(DialogueQuestion question, HeapContainer<int> selectedId, CancellationToken cancellationToken = default, Func<int, CustomSound> customSounds = null) {
            _textboxText.SetNarrationText(question.Text);

            var gridCustomSounds = new Func<Vector2Int, CustomSound>((gridPosition) => customSounds?.Invoke(gridPosition.x));

            var selectedIdVector = new HeapContainer<Vector2Int>();

            var page = new TextboxPage();
            page[0, question.ButtonsRowId] = question.OptionA;
            page[1, question.ButtonsRowId] = question.OptionB;

            yield return Routine.WaitForSubroutine(_textboxButtons.SelectButtonRoutine(new HeapContainer<bool>(), selectedIdVector, PageMode.Horizontal, cancellationToken, false, gridCustomSounds, page));

            selectedId.Value = selectedIdVector.Value.x;

            _textboxText.Clear();
        }

        public IEnumerator<Routine> SelectButtonRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<Vector2Int> selectedId, PageMode pageMode, CancellationToken cancellationToken = default, bool canBeCancelled = true, params TextboxPage[] pages) {
            yield return Routine.WaitForSubroutine(_textboxButtons.SelectButtonRoutine(confirmedSelection, selectedId, pageMode, cancellationToken, canBeCancelled, null, pages));
        }

        private IEnumerator<Routine> PlayDialogueInternalRoutine(Dialogue dialogue, CancellationToken cancellationToken, bool adjustBackgroundMusicVolume) {
            _textboxText.Clear();

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());
            }

            foreach (var line in dialogue.Lines) {
                yield return Routine.WaitForSubroutine(Text.TypeDialogueLineRoutine(line, true, cancellationToken));

                yield return Routine.NextFrame();

                yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame, cancellationToken);

                if (line.TextLine.HasVoiceDub) {
                    _audioPlayer.Stop(line.TextLine.VoiceDubSoundConfig.Name);
                }
            }

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }

            _textboxText.Clear();
        }

        private IEnumerator<Routine> DisplayLineInternalRoutine(DialogueLine line, CancellationToken cancellationToken, bool adjustBackgroundMusicVolume, bool skippable, bool hideTextAfterwards, bool awaitInput) {
            _textboxText.Clear();

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());
            }

            yield return Routine.WaitForSubroutine(Text.TypeDialogueLineRoutine(line, skippable, cancellationToken));

            yield return Routine.NextFrame();

            if (awaitInput) {
                yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame, cancellationToken);
            }
            else {
                yield return Routine.WaitUntil(() => cancellationToken.IsCancellationRequested);
            }

            if (line.TextLine.HasVoiceDub) {
                _audioPlayer.Stop(line.TextLine.VoiceDubSoundConfig.Name);
            }

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }

            if (hideTextAfterwards) {
                _textboxText.Clear();
            }
        }
    }
}