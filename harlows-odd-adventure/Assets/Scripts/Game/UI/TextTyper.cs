using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextTyper : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private InputService input;

        private AudioPlayer _audioPlayer;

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
            TextMeshPro.text = string.Empty;
        }

        public void SetTextImmediately(string text) {
            TextMeshPro.text = text;
        }

        public IEnumerator<Routine> TypeTextRoutine(string text, int charactersPerSecond, bool skippable = true, CancellationToken cancellationToken = default) {
            Clear();

            yield return Routine.WaitForSubroutine(TypeRoutine(text, charactersPerSecond, skippable, cancellationToken));
        }

        public IEnumerator<Routine> TypeTextWithSoundRoutine(string text, int charactersPerSecond, string soundName, SoundMode soundMode, bool skippable = true, CancellationToken cancellationToken = default) {
            Clear();

            yield return Routine.WaitForSubroutine(TypeWithSoundRoutine(text, charactersPerSecond, soundName, soundMode, skippable, cancellationToken));
        }

        private IEnumerator<Routine> TypeRoutine(string text, int charactersPerSecond, bool skippable, CancellationToken cancellationToken) {
            var rightBound = 1f;

            while (!cancellationToken.IsCancellationRequested && rightBound != text.Length) {
                rightBound = skippable && input.Player.X.WasPressedThisFrame()
                    ? text.Length
                    : Mathf.Min(rightBound + Time.deltaTime * charactersPerSecond, text.Length);

                TextMeshPro.text = text[0..Mathf.RoundToInt(rightBound)];

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> TypeWithSoundRoutine(string text, int charactersPerSecond, string soundName, SoundMode soundMode, bool skippable, CancellationToken cancellationToken) {
            var rightBound = 1f;
            var previousRightBound = 1;

            if (soundMode == SoundMode.Single) {
                _audioPlayer.Play(soundName);
            }

            while (!cancellationToken.IsCancellationRequested && rightBound != text.Length) {
                rightBound = skippable && input.Player.X.WasPressedThisFrame()
                    ? text.Length
                    : Mathf.Min(rightBound + Time.deltaTime * charactersPerSecond, text.Length);

                var roundRightBound = (int)rightBound;

                if (roundRightBound != previousRightBound) {
                    TextMeshPro.text = text[0..roundRightBound];
                    var delta = text[previousRightBound..roundRightBound];

                    if (soundMode == SoundMode.Repeat && delta.Any(c => c != ' ')) {
                        _audioPlayer.PlayOneShot(soundName);
                    }

                    previousRightBound = roundRightBound;
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
