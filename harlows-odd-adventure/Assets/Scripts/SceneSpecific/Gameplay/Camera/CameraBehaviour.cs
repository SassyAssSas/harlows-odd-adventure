using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Camera))]
    public class CameraBehaviour : PixelPerfectMonobehaviour {
        private Camera _cameraBuffer;
        private Camera Camera => this.GetComponentBuffer(ref _cameraBuffer);

        private float halfHeight;
        private float halfWidth;
        private float height;
        private float width;

        public Bounds Bounds { get; set; }

        private CancellationTokenSource cts;

        private Player _player;

        [Inject]
        private void Construct(Player player) {
            _player = player;
        }

        protected override void Awake() {
            base.Awake();

            halfHeight = Camera.orthographicSize;
            halfWidth = halfHeight * Camera.aspect;

            height = halfHeight * 2f;
            width = halfWidth * 2f;
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public void FollowPlayer() {
            SetPosition(_player.RoundPosition3D);
        }

        public IEnumerator<Routine> MoveToPlayerPositionOverTimeRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();

            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(MoveToPlayerPositionOverTimeInternalRoutine(timeSeconds, cts.Token));
        }


        private IEnumerator<Routine> MoveToPlayerPositionOverTimeInternalRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            var startPosition = RawPosition3D;
            
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                var targetPosition = ClampPositionWithinBounds(_player.RawPosition);

                RawPosition3D = Vector3.Lerp(startPosition, targetPosition, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        public void SetPosition(Vector2 position) {
            SetRawPosition3D(ClampPositionWithinBounds(position));
        }
        
        private Vector3 ClampPositionWithinBounds(Vector2 position) {
            var clampedPosition = new Vector3(0f, 0f, -10f);

            if (Bounds.extents.x < halfWidth) {
                clampedPosition.x = position.x;
            }
            else {
                var minX = Bounds.min.x + halfWidth;
                var maxX = Bounds.max.x - halfWidth;

                clampedPosition.x = Mathf.Clamp(position.x, minX, maxX);
            }

            if (Bounds.extents.y < halfHeight) {
                clampedPosition.y = position.y;
            }
            else {
                var minY = Bounds.min.y + halfHeight;
                var maxY = Bounds.max.y - halfHeight;

                clampedPosition.y = Mathf.Clamp(position.y, minY, maxY);
            }

            return clampedPosition;
        }
    }
}
