using Codice.CM.Client.Differences;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI), typeof(RectTransform))]
    public class TextTyper : MonoBehaviour {
        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private InputService input;

        private AudioPlayer _audioPlayer;
        private SettingsModel _settingsModel;

        private CancellationTokenSource cts;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, SettingsModel settingsModel) {
            _audioPlayer = audioPlayer;
            _settingsModel = settingsModel;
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

        public string FormatText(string raw) {
            if (raw == string.Empty) {
                return raw;
            }

            var words = raw.Replace(System.Environment.NewLine, string.Empty).Split(' ');
            var text = words[0];
            string buffer;

            for (int i = 1; i < words.Length; i++) {
                buffer = text + " " + words[i];

                text = TextMeshPro.GetPreferredValues(buffer).x <= RectTransform.rect.width
                    ? buffer
                    : $"{text}\n" +
                      $"  {words[i]}";
            }

            return text;
        }

        public void SetTextImmediately(string text, bool format = false) {
            if (format) {
                text = FormatText(text);
            }

            TextMeshPro.text = text;
        }

        public IEnumerator<Routine> TypeTextRoutine(TextLine textLine, bool skippable, CancellationToken cancellationToken = default) {
            TextMeshPro.text = string.Empty;

            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(TypeRoutine(textLine, skippable, cts.Token));
        }

        private IEnumerator<Routine> TypeRoutine(TextLine textLine, bool skippable, CancellationToken cancellationToken) {
            if (string.IsNullOrEmpty(textLine.Text)) {
                Debug.LogWarning($"Text was null or empty.", gameObject);
                yield break;
            }

            var rightBound = 1f;
            var previousRightBound = 1;

            var playDub = textLine.HasVoiceDub && _settingsModel.TTSVoiceDubbing.Value;
            var playTextSfx = textLine.HasTextSfx && !playDub;

            if (playDub) {
                _audioPlayer.PlayOneShot(textLine.VoiceDubSoundConfig.Name);
            }

            while (!cancellationToken.IsCancellationRequested && rightBound != textLine.Text.Length) {
                rightBound = skippable && input.Player.X.WasPressedThisFrame()
                    ? textLine.Text.Length
                    : Mathf.Min(rightBound + Time.deltaTime * textLine.CharactersPerSecond, textLine.Text.Length);

                var roundRightBound = (int)rightBound;

                if (roundRightBound != previousRightBound) {
                    TextMeshPro.text = textLine.Text[0..roundRightBound];
                    var delta = textLine.Text[previousRightBound..roundRightBound];

                    if (playTextSfx && delta.Any(c => c != ' ')) {
                        _audioPlayer.PlayOneShot(textLine.TextSfxSoundConfig.Name);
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
