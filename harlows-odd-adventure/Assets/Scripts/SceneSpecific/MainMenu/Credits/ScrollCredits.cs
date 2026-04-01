using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.MM {
    public class ScrollCredits : PixelPerfectRectTransform {
        [SerializeField]
        private CanvasGroup _background;

        [SerializeField]
        private CanvasGroup _creditsCanvasGroup;

        [SerializeField]
        private PixelPerfectRectTransform _credits;

        [Header("Background")]
        [SerializeField, Min(0f)]
        private float _backgroundFadeInTimeSeconds;

        [SerializeField, Min(0f)]
        private float _backgroundFadeOutTimeSeconds;

        [Header("Scrolling")]
        [SerializeField]
        private float _startVerticalPosition;

        [SerializeField]
        private float _maxVerticalPosition;

        [SerializeField, Min(0f)]
        private float _scrollTimeSeconds;

        [SerializeField, Min(0f)]
        private float _fadeOutDelaySeconds;

        private CancellationTokenSource cts;
        private InputService input;

        protected override void Awake() {
            base.Awake();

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

            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForAny(
                PerformInternalRoutine(cts.Token),
                WaitForCancelInput(cts.Token)
            );

            cts.Cancel();
            cts.Dispose();
            cts = null;
        }

        private IEnumerator<Routine> WaitForCancelInput(CancellationToken cancellationToken) {
            yield return Routine.WaitUntil(input.Player.X.WasPressedThisFrame, cancellationToken);
        }

        private IEnumerator<Routine> PerformInternalRoutine(CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_backgroundFadeInTimeSeconds, cancellationToken, (t) => {
                _background.alpha = Easing.OutSine(t);
            });

            _credits.RawAnchoredPosition = _credits.RawAnchoredPosition.But(y: _startVerticalPosition);
            _creditsCanvasGroup.alpha = 1f;

            yield return Routine.DoOverTime(_scrollTimeSeconds, cancellationToken, (t) => {
                var verticalPosition = Mathf.Lerp(_startVerticalPosition, _maxVerticalPosition, t);

                _credits.RawAnchoredPosition = _credits.RawAnchoredPosition.But(y: verticalPosition);
            });

            yield return Routine.WaitForSeconds(_fadeOutDelaySeconds, cancellationToken);

            yield return Routine.DoOverTime(_backgroundFadeInTimeSeconds, cancellationToken, (t) => {
                _background.alpha = Easing.InSine(1f - t);
                _creditsCanvasGroup.alpha = Easing.OutSine(1f - Mathf.InverseLerp(0f, 0.5f, t));
            });
            
            _background.alpha = 0f;
            _creditsCanvasGroup.alpha = 0f;
        }
    }
}
