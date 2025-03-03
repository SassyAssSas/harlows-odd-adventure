using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator))]
    public class FollowerView : Actor {
        [SerializeField, Min(0)]
        private int _walkingSpeedPixelsPerSecond;
        public float WalkingSpeedUnitsPerSecond => _walkingSpeedPixelsPerSecond * PixelLength;

        [SerializeField, Min(0)]
        private int _runningSpeedPixelsPerSecond;
        public float RunningSpeedUnitsPerSecond => _runningSpeedPixelsPerSecond * PixelLength;

        [SerializeField]
        private float _followerDistance = 1f;

        [SerializeField]
        private Actor _targetActor;

        [SerializeField]
        private bool _runOnStart;

        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);
        public RuntimeAnimatorController AnimatorController {
            get => Animator.runtimeAnimatorController;
            set {
                Animator.runtimeAnimatorController = value;
                UpdateAnimator();
            }
        }

        public override bool IsMoving => currentState?.IsMoving ?? default;
        public override bool IsRunning => currentState?.IsRunning ?? default;
        public override Vector2 MovementDirection => currentState?.MovementDirection ?? default;
        public override Vector2 DeltaRawPosition => currentState?.DeltaRawPosition ?? default;
        public override Vector2 FacingDirection => currentState?.FacingDirection ?? default;

        private Queue<ActorState> states = new();
        private ActorState currentState;

        private CancellationTokenSource cts;

        private readonly Vector2[] diagonals = new Vector2[] {
            new(1, 1), new(-1, 1), new(1, -1), new(-1, -1),
        };

        private void Start() {
            if (_runOnStart) {
                ReinitializeCancellationTokenSource(ref cts);

                Routine.Run(MoveRoutine(cts.Token));
            }
        }

        public override ActorState GetActorState() {
            return currentState;
        }

        public void Restart(CancellationToken cancellationToken = default) {
            Stop();

            Routine.Run(MoveRoutine(cts.Token));
        }

        public void Stop(CancellationToken cancellationToken = default) {
            ReinitializeCancellationTokenSource(ref cts, cancellationToken);

            states.Clear();
            currentState = null;
            RawPosition = _targetActor != null
                ? _targetActor.RoundPosition
                : Vector2.zero;
        }

        private IEnumerator<Routine> MoveRoutine(CancellationToken cancellationToken = default) {
            var movedDistance = 0f;
            var distanceThreshold = _followerDistance;
            
            while (movedDistance < distanceThreshold && !cancellationToken.IsCancellationRequested) {
                if (_targetActor.IsMoving) {
                    movedDistance += WalkingSpeedUnitsPerSecond * Time.fixedDeltaTime;

                    states.Enqueue(_targetActor.GetActorState());
                }
                yield return Routine.WaitForFixedUpdate();
            }

            while (!cancellationToken.IsCancellationRequested) {
                if (_targetActor.IsMoving) {
                    states.Enqueue(_targetActor.GetActorState());
                    currentState = states.Dequeue();

                    UpdatePosition();
                    UpdateAnimator();
                }

                yield return Routine.WaitForFixedUpdate();
            }
        }

        private void UpdatePosition() {
            if (!states.Any(s => !DirectionsSimilar(s.MovementDirection, _targetActor.MovementDirection)) &&
                DirectionsSimilar(_targetActor.MovementDirection, currentState.MovementDirection) &&
                _targetActor.IsRunning == currentState.IsRunning
            ) {
                var direction = (currentState.RoundPosition - _targetActor.RoundPosition).normalized;

                if (IsDiagonal(direction)) {
                    direction = new Vector2(Mathf.Sign(direction.x) * _followerDistance, Mathf.Sign(direction.y) * _followerDistance);
                }

                var magnitude = currentState.IsRunning
                    ? _followerDistance * RunningSpeedUnitsPerSecond / WalkingSpeedUnitsPerSecond
                    : _followerDistance;

                RawPosition = _targetActor.RoundPosition + direction * magnitude; // OH YEAAHHH
            }
            else {
                RawPosition += currentState.DeltaRawPosition;
            }
        }

        private void UpdateAnimator() {
            
        }

        private bool DirectionsSimilar(Vector2 a, Vector2 b) {
            const float error = 0.005f;

            return Vector2.Dot(a.normalized, b.normalized) > 1f - error;
        }

        private bool IsDiagonal(Vector2 direction) {
            return diagonals.Any(d => DirectionsSimilar(d, direction));
        }

        private void ReinitializeCancellationTokenSource(ref CancellationTokenSource cts, CancellationToken linkedCancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedCancellationToken);
        }
    }
}
