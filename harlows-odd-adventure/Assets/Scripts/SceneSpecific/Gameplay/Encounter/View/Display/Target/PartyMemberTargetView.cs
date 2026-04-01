using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class PartyMemberTargetView : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransorm;
        public RectTransform RectTransform => _rectTransorm;

        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;
        public CanvasGroup CanvasGroup => _canvasGroup;

        [SerializeField]
        private Vector2[] _sizes;

        [SerializeField]
        private float _delayTimeSeconds;
        
        private CancellationTokenSource cts;

        private bool isShowing;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        private void Reset() {
            _sizes = Array.Empty<Vector2>();
        }

        public void Show() {
            if (isShowing) {
                return;
            }

            isShowing = true;

            cts?.Cancel();
            cts?.Dispose();
            cts = new();

            CanvasGroup.alpha = 1f;

            Routine.Run(AnimateRoutine(cts.Token));
        }

        public void Hide() {
            if (!isShowing) {
                return;
            }

            isShowing = false;

            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            CanvasGroup.alpha = 0f;
        }
        
        private IEnumerator<Routine> AnimateRoutine(CancellationToken cancellationToken) {
            if (_sizes.Length == 0) {
                Debug.LogWarning("No sizes added.");
                yield break;
            }

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < _sizes.Length && !cancellationToken.IsCancellationRequested; i++) {
                    RectTransform.sizeDelta = _sizes[i];

                    yield return Routine.WaitForSeconds(_delayTimeSeconds, cancellationToken);
                }
            }
        }
    }
}
