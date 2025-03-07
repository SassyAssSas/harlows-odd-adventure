using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextTyper : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private InputService input;

        private AudioPlayer _audioPlayer;

        private CancellationTokenSource cts;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();
        }

        private void OnEnable() {
            input.Enable();
        }

        private void OnDisable() {
            input.Disable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public void Clear() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            TextMeshPro.text = string.Empty;
        }

        public void SetTextImmediately(string text) {
            TextMeshPro.text = text;
        }

        public IEnumerator<Routine> TypeTextRoutine(TextLine textLine, CancellationToken cancellationToken = default) {
            TextMeshPro.text = string.Empty;

            ResetCancellationTokenSource(cancellationToken);

            yield return textLine.HasSound
                ? Routine.WaitForSubroutine(TypeWithSoundRoutine(textLine, cts.Token))
                : Routine.WaitForSubroutine(TypeRoutine(textLine, cts.Token));
        }

        private IEnumerator<Routine> TypeRoutine(TextLine textLine, CancellationToken cancellationToken) {
            if (string.IsNullOrEmpty(textLine.Text)) {
                Debug.LogWarning($"Text was null or empty.", gameObject);
                yield break;
            }

            var rightBound = 1f;
            
            while (!cancellationToken.IsCancellationRequested && rightBound != textLine.Text.Length) {
                rightBound = textLine.Skippable && input.Player.X.WasPressedThisFrame()
                    ? textLine.Text.Length
                    : Mathf.Min(rightBound + Time.deltaTime * textLine.CharactersPerSecond, textLine.Text.Length);

                TextMeshPro.text = textLine.Text[0..Mathf.RoundToInt(rightBound)];

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> TypeWithSoundRoutine(TextLine textLine, CancellationToken cancellationToken) {
            if (string.IsNullOrEmpty(textLine.Text)) {
                Debug.LogWarning($"Text was null or empty.", gameObject);
                yield break;
            }

            var rightBound = 1f;
            var previousRightBound = 1;

            if (textLine.SoundMode == SoundMode.Single) {
                _audioPlayer.PlayOneShot(textLine.Sound.Name);
            }

            while (!cancellationToken.IsCancellationRequested && rightBound != textLine.Text.Length) {
                rightBound = textLine.Skippable && input.Player.X.WasPressedThisFrame()
                    ? textLine.Text.Length
                    : Mathf.Min(rightBound + Time.deltaTime * textLine.CharactersPerSecond, textLine.Text.Length);

                var roundRightBound = (int)rightBound;

                if (roundRightBound != previousRightBound) {
                    TextMeshPro.text = textLine.Text[0..roundRightBound];
                    var delta = textLine.Text[previousRightBound..roundRightBound];

                    if (textLine.SoundMode == SoundMode.Repeat && delta.Any(c => c != ' ')) {
                        _audioPlayer.PlayOneShot(textLine.Sound.Name);
                    }

                    previousRightBound = roundRightBound;
                }

                yield return Routine.NextFrame();
            }
        }

        private void ResetCancellationTokenSource(CancellationToken linkedToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedToken);
        }
    }
}
