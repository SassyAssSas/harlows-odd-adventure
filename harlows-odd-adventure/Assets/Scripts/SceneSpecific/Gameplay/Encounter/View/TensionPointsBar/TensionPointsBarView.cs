using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class TensionPointsBarView : MonoBehaviour {
        [SerializeField]
        private RectTransform _decorations;

        [SerializeField]
        private RawImage _mainFilling;

        [SerializeField]
        private RectTransform _whiteStretch;

        [SerializeField]
        private RectTransform _previewRectTransform;

        [SerializeField]
        private CanvasGroup _previewCanvasGroup;

        [SerializeField]
        private Color _defaultColor;

        [SerializeField]
        private Color _maxColor;

        [SerializeField]
        private ShadowPercentageValueView _valueDisplay;

        [SerializeField]
        private float _decreaseAnimationTimeSeconds;

        [SerializeField]
        private float _previewMinAlpha;

        [SerializeField]
        private float _previewMaxAlpha;

        [SerializeField]
        private float _previewFickerCycleTimeSeconds;

        [SerializeField]
        private int _barFullHeight = 158;

        [SerializeField]
        private float _changeColorTimeSeconds;

        public int Value { get; private set; }

        private CancellationTokenSource animationCts;
        private CancellationTokenSource previewCts;
    

        private void OnDestroy() {
            previewCts?.Cancel();
            previewCts?.Dispose();
            previewCts = null;

            animationCts?.Cancel();
            animationCts?.Dispose();
            animationCts = null;
        }

        public void SetValue(int value, bool animate = true) {
            value = Mathf.Clamp(value, 0, 100);

            var previousValue = Value;
            Value = value;

            animationCts?.Cancel();
            animationCts?.Dispose();
            animationCts = null;

            if (animate) {
                animationCts = new();

                if (previousValue < value) {
                    Routine.Run(AnimateIncreaseRoutine(previousValue, Value, animationCts.Token));
                }
                else {
                    Routine.Run(AnimateDecreaseRoutine(previousValue, Value, animationCts.Token));
                }
            }
            else {
                UpdateView();
            }
        }

        public void StartPreview(int value) {
            previewCts?.Cancel();
            previewCts?.Dispose();
            previewCts = new();

            Routine.Run(AnimatePreviewRoutine(value, previewCts.Token));
        }

        public void StopPreview() {
            previewCts?.Cancel();
            previewCts?.Dispose();
            previewCts = null;
        }

        private IEnumerator<Routine> AnimatePreviewRoutine(int value, CancellationToken cancellationToken) {
            _previewRectTransform.sizeDelta = _previewRectTransform.sizeDelta.But(y: PercentageToHeight(value));

            var halfCycleTimeSeconds = _previewFickerCycleTimeSeconds / 2f;

            float elapsedTime;

            while (!cancellationToken.IsCancellationRequested) {
                elapsedTime = 0f;

                while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                    elapsedTime = halfCycleTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / halfCycleTimeSeconds)
                    : 1f;

                    _previewCanvasGroup.alpha = elapsedTime;

                    yield return Routine.NextFrame();
                }

                elapsedTime = 0f;

                while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                    elapsedTime = halfCycleTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / halfCycleTimeSeconds)
                    : 1f;

                    _previewCanvasGroup.alpha = 1f - elapsedTime;

                    yield return Routine.NextFrame();
                }
            }

            _previewCanvasGroup.alpha = 0f;
        }

        private IEnumerator<Routine> AnimateDecreaseRoutine(int fromValue, int toValue, CancellationToken cancellationToken) {
            if (fromValue == toValue) {
                yield break;
            }

            var elapsedTime = 0f;

            var startHeight = PercentageToHeight(fromValue);
            var targetHeight = PercentageToHeight(toValue);

            _mainFilling.rectTransform.sizeDelta = _mainFilling.rectTransform.sizeDelta.But(y: targetHeight);

            var startColor = fromValue == 100
                    ? _maxColor
                    : _defaultColor;

            var targetColor = toValue == 100
                    ? _maxColor
                    : _defaultColor;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _decreaseAnimationTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _decreaseAnimationTimeSeconds)
                    : 1f;

                var t = Easing.OutCirc(elapsedTime);

                var height = Mathf.RoundToInt(Mathf.Lerp(startHeight, targetHeight, t));
                var value = Mathf.RoundToInt(Mathf.Lerp(fromValue, toValue, t));

                _decorations.sizeDelta = _decorations.sizeDelta.But(y: height);
                _valueDisplay.Value = value;

                _mainFilling.color = Color.Lerp(startColor, targetColor, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateIncreaseRoutine(int fromValue, int toValue, CancellationToken cancellationToken) {
            if (fromValue == toValue) {
                yield break;
            }

            var elapsedTime = 0f;

            var targetFillingHeight = PercentageToHeight(toValue);

            _mainFilling.rectTransform.sizeDelta = _mainFilling.rectTransform.sizeDelta.But(y: targetFillingHeight);
            _decorations.sizeDelta = _decorations.sizeDelta.But(y: targetFillingHeight);

            var startWhiteHeight = targetFillingHeight - PercentageToHeight(fromValue);

            var startColor = fromValue == 100
                    ? _maxColor
                    : _defaultColor;

            var targetColor = toValue == 100
                    ? _maxColor
                    : _defaultColor;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _decreaseAnimationTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _decreaseAnimationTimeSeconds)
                    : 1f;

                var t = Easing.OutSine(elapsedTime);

                var height = Mathf.RoundToInt(Mathf.Lerp(startWhiteHeight, 0, t));
                var value = Mathf.RoundToInt(Mathf.Lerp(fromValue, toValue, t));

                _whiteStretch.sizeDelta = _whiteStretch.sizeDelta.But(y: height);

                _valueDisplay.Value = value;

                _mainFilling.color = Color.Lerp(startColor, targetColor, elapsedTime);

                yield return Routine.NextFrame();
            }

            _whiteStretch.sizeDelta = _whiteStretch.sizeDelta.But(y: 0);
        }

        private void UpdateView() {
            var fillingHeight = PercentageToHeight(Value);

            _mainFilling.rectTransform.sizeDelta = _mainFilling.rectTransform.sizeDelta.But(y: fillingHeight);
            _mainFilling.color = Value == 100
                ? _maxColor
                : _defaultColor;

            _decorations.sizeDelta = _decorations.sizeDelta.But(y: fillingHeight);

            _valueDisplay.Value = Value;
        }

        private int PercentageToHeight(int percentage) {
            return Mathf.RoundToInt(percentage / 100f * _barFullHeight);
        }
    }
}
