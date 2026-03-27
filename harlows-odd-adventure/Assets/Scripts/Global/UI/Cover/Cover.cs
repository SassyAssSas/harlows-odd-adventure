using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(CanvasGroup))]
    public class Cover : MonoBehaviour {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }


        public void Show() {
            CancelAndDisposeCancellatonTokenSource();

            _canvasGroup.alpha = 1f; 
        }

        public void Hide() {
            CancelAndDisposeCancellatonTokenSource();

            _canvasGroup.alpha = 0f;
        }

        public void Show(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetCancellatonTokenSource(cancellationToken);

            Routine.Run(EaseAlpha(cts.Token, 0, 1, timeSeconds));
        }

        public void Hide(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetCancellatonTokenSource(cancellationToken);

            Routine.Run(EaseAlpha(cts.Token, 1, 0, timeSeconds));
        }

        public IEnumerator<Routine> ShowRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetCancellatonTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(EaseAlpha(cts.Token, 0, 1, timeSeconds));
        }

        public IEnumerator<Routine> HideRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetCancellatonTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(EaseAlpha(cts.Token, 1, 0, timeSeconds));
        }

        private IEnumerator<Routine> EaseAlpha(CancellationToken cancellationToken, float startAlpha, float targetAlpha, float timeSeconds) {
            var elapsedTime = Mathf.InverseLerp(startAlpha, targetAlpha, _canvasGroup.alpha);
            
            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        private void ResetCancellatonTokenSource(CancellationToken linkedCancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedCancellationToken);
        }


        private void CancelAndDisposeCancellatonTokenSource() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }
    }
}
