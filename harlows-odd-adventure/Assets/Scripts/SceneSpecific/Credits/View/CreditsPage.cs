using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class CreditsPage : MonoBehaviour {
        [SerializeField]
        private float _fadeTimeSeconds = 1f;

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        public IEnumerator<Routine> ShowRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(FadeInRoutine(cancellationToken));

            yield return Routine.WaitForSubroutine(OnShowRoutine(cancellationToken));

            yield return Routine.WaitForSubroutine(FadeOutRoutine(cancellationToken));
        }

        private IEnumerator<Routine> FadeInRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _fadeTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _fadeTimeSeconds)
                    : 1f;

                CanvasGroup.alpha = elapsedTime;

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> FadeOutRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _fadeTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _fadeTimeSeconds)
                    : 1f;

                CanvasGroup.alpha = 1f - elapsedTime;

                yield return Routine.NextFrame();
            }
        }

        protected abstract IEnumerator<Routine> OnShowRoutine(CancellationToken cancellationToken);
    }
}
