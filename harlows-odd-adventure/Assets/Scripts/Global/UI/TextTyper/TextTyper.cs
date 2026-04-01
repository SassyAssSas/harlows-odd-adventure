using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI), typeof(RectTransform))]
    public class TextTyper : MonoBehaviour {
        [SerializeField, GetComponent]
        private TextMeshProUGUI _textMeshPro;

        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        private InputService input;

        private AudioPlayer _audioPlayer;
        private SettingsModel _settingsModel;

        private CancellationTokenSource cts;

        private const string DelayRegex = @"[""^""][0-9]{1,}(?:[.][0-9]{1,})*";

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
            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            input.Disable();
            input.Dispose();
        }

        public void Clear() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            _textMeshPro.text = string.Empty;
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

                text = _textMeshPro.GetPreferredValues(buffer).x <= _rectTransform.rect.width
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

            _textMeshPro.text = text;
        }

        public IEnumerator<Routine> TypeTextRoutine(TextLine textLine, bool skippable, CancellationToken cancellationToken = default) {
            _textMeshPro.text = string.Empty;

            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(TypeRoutine(textLine, skippable, cts.Token));
        }

        private IEnumerator<Routine> TypeRoutine(TextLine textLine, bool skippable, CancellationToken cancellationToken) {
            if (string.IsNullOrEmpty(textLine.Text)) {
                Debug.LogWarning($"Text was null or empty.", gameObject);
                yield break;
            }
            
            var playDub = textLine.HasVoiceDub && _settingsModel.TTSVoiceDubbing.Value;
            var playTextSfx = textLine.HasTextSfx && !playDub;

            if (playDub) {
                _audioPlayer.PlayOneShot(textLine.VoiceDubSoundConfig.Name);
            }
            
            var matches = Regex.Matches(textLine.Text, DelayRegex);
            var parts = Regex.Split(textLine.Text, DelayRegex);
            var completedPartsText = string.Empty;

            var skip = false;

            var weights = new WeightsFairnessSystem(textLine.TotalTextSfxSoundsAmount, 1f);

            for (int i = 0; i < parts.Length && !cancellationToken.IsCancellationRequested; i++) {
                var part = parts[i];

                var soundTimeCount = 0f;

                var boundTimeCount = 1f;
                var previousRightBound = i == 0 ? 1 : 0;

                while (!cancellationToken.IsCancellationRequested && boundTimeCount != part.Length) {
                    skip |= skippable && input.Player.X.WasPressedThisFrame();

                    if (skip) {
                        break;
                    }

                    soundTimeCount += Time.deltaTime;
                    boundTimeCount = Mathf.Min(boundTimeCount + Time.deltaTime * textLine.CharactersPerSecond, part.Length);
                    
                    var rightBound = Mathf.RoundToInt(boundTimeCount);

                    if (rightBound != previousRightBound) {
                        var delta = part[previousRightBound..rightBound];

                        if (delta.Contains("§")) {
                            skip = true;
                            break;
                        }

                        var tagOpeningBracketId = delta.IndexOf('<');

                        if (tagOpeningBracketId == -1) {
                            if (playTextSfx && delta.Any(c => c != ' ') && soundTimeCount >= textLine.TextSfxMinDelaySeconds) {
                                var sound = textLine.GetTextSFX(weights.GetRandomIdAndRecalculateWeights());

                                _audioPlayer.PlayOneShot(sound.Name);
                                soundTimeCount = 0f;
                            }
                        }
                        else {
                            var tagClosingBracketId = part[previousRightBound..].IndexOf('>');

                            if (tagClosingBracketId == -1) {
                                Debug.LogError("Couldn't find rich text tag closing bracket.");
                                rightBound = part.Length;
                            }
                            else {
                                rightBound = Mathf.Max(rightBound, previousRightBound + tagClosingBracketId + 1);
                            }

                            boundTimeCount = rightBound;
                        }

                        _textMeshPro.text = completedPartsText + part[0..rightBound];

                        previousRightBound = rightBound;
                    }

                    yield return Routine.NextFrame();
                }

                if (skip) {
                    _textMeshPro.text = string.Concat(parts.Select(p => p.Replace("§", string.Empty)));
                    break;
                } 

                completedPartsText += part;

                if (i != parts.Length - 1 && playDub) {
                    var delay = float.Parse(matches[i].Value[1..], CultureInfo.InvariantCulture);

                    yield return Routine.WaitForSeconds(delay, cancellationToken);
                }
            }
        }

        private void ResetCancellationTokenSource(CancellationToken linkedToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedToken);
        }
    }
}
