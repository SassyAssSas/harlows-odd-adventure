using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Credits {
    [RequireComponent(typeof(RectTransform))]
    public class OrnamentView : MonoBehaviour {
        [SerializeField]
        private RectTransform _rectTransform;

        [SerializeField]
        private float _movementCycleTimeSeconds;

        [SerializeField]
        private float _startCycleVerticalPosition = 0;

        [SerializeField]
        private float _endCycleVerticalPosition = -960;

        public bool IsMoving { get; private set; }

        private CancellationTokenSource cts;

        public IEnumerator<Routine> MoveRoutine(float timeSeconds, CancellationToken cancellationToken) {
            if (IsMoving) {
                Debug.LogWarning("Ornament is already moving.");
                yield break;
            }

            IsMoving = true;

            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(MoveRoutine(cts.Token));

            yield return Routine.WaitForSeconds(timeSeconds);

            cts.Cancel();
            cts.Dispose();

            IsMoving = false;
        }

        private IEnumerator<Routine> MoveRoutine(CancellationToken cancellationToken) {
            var startPosition = _rectTransform.anchoredPosition.But(y: _startCycleVerticalPosition);
            var targetPosition = _rectTransform.anchoredPosition.But(y: _endCycleVerticalPosition);

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.DoOverTime(_movementCycleTimeSeconds, cancellationToken, (t) => {
                    _rectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
                });
            }
        }
    }
}
