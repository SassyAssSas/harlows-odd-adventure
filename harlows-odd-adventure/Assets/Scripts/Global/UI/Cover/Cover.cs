using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(CanvasGroup))]
    public class Cover : MonoBehaviour {
        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public void Show(float timeSeconds) {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            Routine.Run(EaseAlpha(cts.Token, 0, 1, timeSeconds));
        }

        public void Hide(float timeSeconds) {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            Routine.Run(EaseAlpha(cts.Token, 1, 0, timeSeconds));
        }

        public IEnumerator<Routine> ShowRoutine(float timeSeconds) {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            yield return Routine.WaitForSubroutine(EaseAlpha(cts.Token, 0, 1, timeSeconds));
        }

        public IEnumerator<Routine> HideRoutine(float timeSeconds) {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            yield return Routine.WaitForSubroutine(EaseAlpha(cts.Token, 1, 0, timeSeconds));
        }

        private IEnumerator<Routine> EaseAlpha(CancellationToken cancellationToken, float startAlpha, float targetAlpha, float timeSeconds) {
            var elapsedTime = Mathf.InverseLerp(startAlpha, targetAlpha, CanvasGroup.alpha);

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                CanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
