using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform))]
    public class ItemInfoView : MonoBehaviour {
        [SerializeField]
        private float _movementFullCycleTimeSeconds;

        [SerializeField]
        private Vector2Int _visiblePosition;

        [SerializeField]
        private Vector2Int _hiddenPosition;

        [SerializeField]
        private ItemInfoCharacterStatsDeltaView[] _charactersStatsDeltaViews;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private CancellationTokenSource cts;

        private bool isMovingIn;
        private float movementElapsedTime;

        private void OnValidate() {
            _charactersStatsDeltaViews ??= new ItemInfoCharacterStatsDeltaView[3];
            
            if (_charactersStatsDeltaViews.Length != 3) {
                Debug.LogWarning("There must be exactly 3 character stats delta views.");

                Array.Resize(ref _charactersStatsDeltaViews, 3);
            }
        }

        public IEnumerator<Routine> MoveInRoutine(CancellationToken cancellationToken) {
            ResetCancellationTokenSource();

            yield return Routine.WaitForSubroutine(MoveRoutine(true, cancellationToken));
        }

        public IEnumerator<Routine> MoveOutRoutine(CancellationToken cancellationToken) {
            ResetCancellationTokenSource();

            yield return Routine.WaitForSubroutine(MoveRoutine(false, cancellationToken));
        }

        private IEnumerator<Routine> MoveRoutine(bool moveIn, CancellationToken cancellationToken) {
            if (isMovingIn != moveIn) {
                movementElapsedTime = 1f - movementElapsedTime;
                isMovingIn = moveIn;
            }

            (Vector2Int start, Vector2Int target) points = moveIn
                    ? (_hiddenPosition, _visiblePosition)
                    : (_visiblePosition, _hiddenPosition);

            while (movementElapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                movementElapsedTime = _movementFullCycleTimeSeconds > 0
                    ? Mathf.Clamp01(movementElapsedTime + Time.deltaTime / _movementFullCycleTimeSeconds)
                    : 1f;

                var t = Easing.OutExpo(movementElapsedTime);

                RectTransform.anchoredPosition = Vector2.Lerp(points.start, points.target, t);
                
                yield return Routine.NextFrame();
            }
        }

        private void ResetCancellationTokenSource() {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();
        }
    }
}
