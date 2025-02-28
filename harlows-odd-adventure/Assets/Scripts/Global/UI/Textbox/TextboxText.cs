using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    public class TextboxText : MonoBehaviour {
        [Header("UI")]
        [SerializeField]
        private Image _avatarDisplay;

        [SerializeField]
        private TextMeshProUGUI _narrationTextDisplay;

        [SerializeField]
        private TextMeshProUGUI _characterTextDisplay;

        [SerializeField]
        private TextMeshProUGUI _buttonAlignedTextDisplay;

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

            _narrationTextDisplay.text = string.Empty;
            _narrationTextDisplay.gameObject.SetActive(false);

            _characterTextDisplay.text = string.Empty;
            _characterTextDisplay.gameObject.SetActive(false);

            _buttonAlignedTextDisplay.text = string.Empty;
            _buttonAlignedTextDisplay.gameObject.SetActive(false);
        }

        public void SetButtonAlignedText(string text) {
            Clear();

            _buttonAlignedTextDisplay.gameObject.SetActive(true);

            _buttonAlignedTextDisplay.text = text;
        }

        public void SetNarrationText(string text) {
            Clear();

            _narrationTextDisplay.gameObject.SetActive(true);

            _narrationTextDisplay.text = text;
        }

        public IEnumerator<Routine> TypeNarrationTextRoutine(string text, int charactersPerSecond, Action<string> onProgress = null, bool skippable = true, CancellationToken cancellationToken = default) {
            Clear();

            _narrationTextDisplay.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(TypeTextRoutine(_narrationTextDisplay, text, charactersPerSecond, onProgress, skippable, cancellationToken));
        }

        public IEnumerator<Routine> TypeCharacterTextRoutine(Sprite avatar, string text, int charactersPerSecond, Action<string> onProgress = null, bool skippable = true, CancellationToken cancellationToken = default) {
            Clear();

            _avatarDisplay.sprite = avatar;
            _avatarDisplay.gameObject.SetActive(true);

            _characterTextDisplay.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(TypeTextRoutine(_characterTextDisplay, text, charactersPerSecond, onProgress, skippable, cancellationToken));
        }

        private IEnumerator<Routine> TypeTextRoutine(TextMeshProUGUI textMeshProDisplay, string text, int charactersPerSecond, Action<string> onProgress = null, bool skippable = true, CancellationToken cancellationToken = default) {
            var rightBound = 1f;
            var previousRightBound = 1;

            string delta;

            while (!cancellationToken.IsCancellationRequested && rightBound != text.Length) {
                rightBound = skippable && input.Player.X.WasPressedThisFrame()
                    ? text.Length
                    : Mathf.Min(rightBound + Time.fixedDeltaTime * charactersPerSecond, text.Length);

                var roundRightBound = (int)rightBound;

                if (roundRightBound != previousRightBound) {
                    textMeshProDisplay.text = text[0..roundRightBound];
                    delta = text[previousRightBound..roundRightBound];

                    onProgress?.Invoke(delta);

                    previousRightBound = roundRightBound;
                }

                yield return Routine.WaitForFixedUpdate();
            }
        }
    }
}
