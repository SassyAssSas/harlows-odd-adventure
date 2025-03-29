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
        private RectTransform _preview;

        [SerializeField]
        private Color _defaultColor;

        [SerializeField]
        private Color _maxColor;

        [SerializeField]
        private ShadowPercentageValueView _valueDisplay;

        [SerializeField]
        private float _decreaseAnimationTimeSeconds;

        public int Value { get; private set; }

        public void SetValue(int value, bool animate = true) {
            value = Mathf.Clamp(value, 0, 100);

            var previousValue = Value;
            Value = value;

            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            if (animate) {
                cts = new();

                if (previousValue < value) {
                    Routine.Run(AnimateIncreaseRoutine(previousValue, Value, cts.Token));
                }
                else {
                    Routine.Run(AnimateDecreaseRoutine(previousValue, Value, cts.Token));
                }
            }
            else {
                UpdateView();
            }
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        private CancellationTokenSource cts;

        private IEnumerator<Routine> AnimateDecreaseRoutine(int fromValue, int toValue, CancellationToken cancellationToken) {
            if (fromValue == toValue) {
                yield break;
            }

            var elapsedTime = 0f;

            var startScale = fromValue / 100f;
            var targetScale = toValue / 100f;

            _mainFilling.rectTransform.localScale = _mainFilling.rectTransform.localScale.But(y: Value / 100f);

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _decreaseAnimationTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime)
                    : 1f;

                var t = Easing.OutQuart(elapsedTime);

                var scale = Mathf.Lerp(startScale, targetScale, t);
                var value = Mathf.RoundToInt(Mathf.Lerp(fromValue, toValue, t));

                _decorations.localScale = _decorations.localScale.But(y: scale);
                _valueDisplay.Value = value;

                yield return Routine.NextFrame();
            }

            _mainFilling.color = Value == 100
               ? _maxColor
               : _defaultColor;
        }

        private IEnumerator<Routine> AnimateIncreaseRoutine(int fromValue, int toValue, CancellationToken cancellationToken) {
            if (fromValue == toValue) {
                yield break;
            }

            UpdateView();
        }

        private void UpdateView() {
            _mainFilling.rectTransform.localScale = _mainFilling.rectTransform.localScale.But(y: Value / 100f);
            _mainFilling.color = Value == 100
                ? _maxColor
                : _defaultColor;

            _decorations.localScale = _decorations.localScale.But(y: Value / 100f);

            _valueDisplay.Value = Value;
        }
    }
}
