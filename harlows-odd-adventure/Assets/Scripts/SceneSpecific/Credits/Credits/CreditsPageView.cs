using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class CreditsPageView : MonoBehaviour {
        [SerializeField]
        private TextMeshProUGUI _title;

        [SerializeField]
        private CreditView[] _creditsViews;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private const int CreditsViewsAmount = 5;

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        private void OnValidate() {
            _creditsViews ??= new CreditView[CreditsViewsAmount];

            if (_creditsViews.Length != CreditsViewsAmount) {
                Array.Resize(ref _creditsViews, CreditsViewsAmount);
            }
        }

        public IEnumerator<Routine> FadeInRoutine(CancellationToken cancellationToken) {
            ReinitializeCancellationTokenSource(ref cts, cancellationToken);

            throw new NotImplementedException();
        }

        public IEnumerator<Routine> FadeOutRoutine(CancellationToken cancellationToken) {
            ReinitializeCancellationTokenSource(ref cts, cancellationToken);

            throw new NotImplementedException();
        }

        public IEnumerator<Routine> FadeOutInternalRoutine(CancellationToken cancellationToken) {
            throw new NotImplementedException();
            /*
            var elapsedTime = 0f;

            while (elapsedTime != 1 && !cancellationToken.IsCancellationRequested) {

               
            }*/
        }

        private void ReinitializeCancellationTokenSource(ref CancellationTokenSource cts, CancellationToken linkedCancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedCancellationToken);
        }
    }
}
