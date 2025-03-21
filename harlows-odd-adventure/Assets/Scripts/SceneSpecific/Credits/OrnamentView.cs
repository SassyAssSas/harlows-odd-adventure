using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(RectTransform))]
    public class OrnamentView : MonoBehaviour {
        [SerializeField]
        private float _movementCycleTimeSeconds;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public IEnumerator<Routine> MoveRoutine(CancellationToken cancellationToken) {
            var startPosition = RectTransform.anchoredPosition.But(y: 0);
            var targetPosition = RectTransform.anchoredPosition.But(y: -960);

            while (!cancellationToken.IsCancellationRequested) {
                var elapsedTime = 0f;

                while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                    elapsedTime = _movementCycleTimeSeconds > 0
                        ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _movementCycleTimeSeconds)
                        : 1f;

                    RectTransform.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, elapsedTime);

                    yield return Routine.NextFrame();
                }
            }
        }
    }
}
