using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Global.UI {
    public class TextboxText : MonoBehaviour {
        [Header("UI")]
        [SerializeField]
        private Image _avatarDisplay;

        [SerializeField]
        private TextTyper _narrationTextDisplay;

        [SerializeField]
        private TextTyper _characterTextDisplay;

        [SerializeField]
        private TextTyper _buttonAlignedTextDisplay;

        private InputService input;

        private void Awake() {
            input = new();
        }

        public void OnEnable() {
            input.Enable();
        }

        public void OnDisable() {
            input.Disable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public void Clear() {
            _avatarDisplay.gameObject.SetActive(false);

            _narrationTextDisplay.Clear();
            _characterTextDisplay.Clear();
            _buttonAlignedTextDisplay.Clear();
        }

        public void SetButtonAlignedText(string text) {
            Clear();

            _buttonAlignedTextDisplay.SetTextImmediately(text);
        }

        public void SetNarrationText(string text, bool format = false) {
            Clear();

            _narrationTextDisplay.SetTextImmediately(text, format);
        }

        public string FormatNarrationText(string raw) {
            return _narrationTextDisplay.FormatText(raw);
        }

        public IEnumerator<Routine> TypeDialogueLineRoutine(DialogueLine dialogueLine, bool skippable = true, CancellationToken cancellationToken = default) {
            Clear();

            yield return dialogueLine.Avatar != null
                ? Routine.WaitForSubroutine(TypeCharacterTextRoutine(dialogueLine.Avatar, dialogueLine.TextLine, skippable, cancellationToken))
                : Routine.WaitForSubroutine(TypeNarrationTextRoutine(dialogueLine.TextLine, skippable, cancellationToken));
        }

        public IEnumerator<Routine> TypeNarrationTextRoutine(TextLine textLine, bool skippable = true, CancellationToken cancellationToken = default) {
            Clear();

            yield return Routine.WaitForSubroutine(_narrationTextDisplay.TypeTextRoutine(textLine, skippable, cancellationToken));
        }

        public IEnumerator<Routine> TypeCharacterTextRoutine(Sprite avatar, TextLine textLine, bool skippable = true, CancellationToken cancellationToken = default) {
            Clear();

            _avatarDisplay.sprite = avatar;
            _avatarDisplay.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_characterTextDisplay.TypeTextRoutine(textLine, skippable, cancellationToken));
        }
    }
}
