using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(CanvasGroup))]
    public class Cover : MonoBehaviour {
        private CanvasGroup _canvasGroup;

        private CancellationTokenSource cts;

        private void Awake() {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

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
            if (timeSeconds == 0) {
                _canvasGroup.alpha = targetAlpha;

                yield break;
            }

            var elapsedTime = 0f;

            while (!cancellationToken.IsCancellationRequested && elapsedTime <= 1f) {
                elapsedTime += Time.deltaTime / timeSeconds;

                _canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
