using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Credits {
    public class CreditsPage : MonoBehaviour {
        [Header("References")]
        [SerializeField]
        private CanvasGroup _title;

        [SerializeField]
        private CanvasGroup[] _subPages = Array.Empty<CanvasGroup>();

        [Header("Timings")]
        [SerializeField, Min(0f)]
        private float _fadeInTimeSeconds = 0.25f;

        [SerializeField, Min(0f)]
        private float _showPageTimeSeconds = 4f;

        [SerializeField, Min(0f)]
        private float _fadeOutTimeSeconds = 0.25f;

        [SerializeField, Min(0f)]
        private float _nextSubPageDelaySeconds = 0.2f;

        public IEnumerator<Routine> ShowRoutine(CancellationToken cancellationToken) {
            if (_subPages.Length == 0) {
                Debug.LogWarning("Page has no subpages. It will be skipped. (Why is it even here?)");
                yield break;
            }

            yield return Routine.WaitForSubroutine(FadeInRoutine(cancellationToken, _title, _subPages[0]));

            yield return Routine.WaitForSeconds(_showPageTimeSeconds, cancellationToken);

            if (_subPages.Length > 1) {
                for (int i = 1; i < _subPages.Length; i++) {
                    yield return Routine.WaitForSubroutine(FadeOutRoutine(cancellationToken, _subPages[i - 1]));

                    yield return Routine.WaitForSeconds(_nextSubPageDelaySeconds, cancellationToken);

                    yield return Routine.WaitForSubroutine(FadeInRoutine(cancellationToken, _subPages[i]));

                    yield return Routine.WaitForSeconds(_showPageTimeSeconds, cancellationToken);
                }
            }

            yield return Routine.WaitForSubroutine(FadeOutRoutine(cancellationToken, _title, _subPages[^1]));
        }

        private IEnumerator<Routine> FadeInRoutine(CancellationToken cancellationToken, params CanvasGroup[] canvasGroups) {
            yield return Routine.DoOverTime(_fadeInTimeSeconds, cancellationToken, (t) => {
                foreach (var canvasGroup in canvasGroups) {
                    canvasGroup.alpha = t;
                }
            });
        }

        private IEnumerator<Routine> FadeOutRoutine(CancellationToken cancellationToken, params CanvasGroup[] canvasGroups) {
            yield return Routine.DoOverTime(_fadeOutTimeSeconds, cancellationToken, (t) => {
                foreach (var canvasGroup in canvasGroups) {
                    canvasGroup.alpha = 1f - t;
                }
            });
        }
    }
}
