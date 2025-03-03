using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator))]
    public class PartyFollower : Actor {
        [SerializeField, Min(0)]
        private int _walkingSpeedPixelsPerSecond;
        public float WalkingSpeedUnitsPerSecond => _walkingSpeedPixelsPerSecond * PixelLength;

        [SerializeField, Min(0)]
        private int _runningSpeedPixelsPerSecond;
        public float RunningSpeedUnitsPerSecond => _runningSpeedPixelsPerSecond * PixelLength;

        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);
        public RuntimeAnimatorController AnimatorController {
            get => Animator.runtimeAnimatorController;
            set {
                Animator.runtimeAnimatorController = value;

                Idle();
            }
        }

        public override bool IsMoving => currentState?.IsMoving ?? default;
        public override bool IsRunning => currentState?.IsRunning ?? default;
        public override Vector2 MovementDirection => currentState?.MovementDirection ?? default;
        public override Vector2 DeltaRawPosition => currentState?.DeltaRawPosition ?? default;
        public override Vector2 FacingDirection => currentState?.FacingDirection ?? Vector2.down;

        private Queue<ActorState> states = new();
        private ActorState currentState;

        private Vector2[] diagonals = new Vector2[] {
            new(1, 1),
            new(-1, 1),
            new(1, -1),
            new(-1, -1),
        };

        private float _followerDistance = 1f;

        public override ActorState GetActorState() {
            return new ActorState(this, RoundPosition, MovementDirection, DeltaRawPosition, FacingDirection, IsRunning, IsMoving);
        }

        public void ClearStates() {
            states.Clear();
            currentState = null;
        }

        public void AppendState(ActorState characterState) {
            states.Enqueue(characterState);
        }

        public void NextState() {
            if (states.TryDequeue(out ActorState state)) {
                currentState = state;

                UpdatePositionFromCurrentState();
                UpdateAnimationFromCurrentState();
            }
        }

        private void UpdatePositionFromCurrentState() { // Went an extra thousand miles just not to lock at 30fps
            var currentTargetActorState = currentState.Actor.GetActorState();

            var stateHorizontalMovement = currentState.MovementDirection.x;
            var stateVerticalMovement = currentState.MovementDirection.y;
            
            if (currentTargetActorState.IsRunning == currentState.IsRunning &&
                states.All(s => Normalize(s.MovementDirection.x) == Normalize(stateHorizontalMovement)) &&
                Normalize(currentTargetActorState.MovementDirection.x) == Normalize(stateHorizontalMovement)
            ) {
                var direction = Normalize(currentState.RoundPosition.x - currentTargetActorState.RoundPosition.x);

                var magnitude = currentState.IsRunning
                    ? _followerDistance * RunningSpeedUnitsPerSecond / WalkingSpeedUnitsPerSecond
                    : _followerDistance;

                RawPosition = RawPosition.But(x: currentTargetActorState.RoundPosition.x + direction * magnitude);
            }
            else {
                RawPosition += currentState.DeltaRawPosition.But(y: 0);
            }
            
            if (currentTargetActorState.IsRunning == currentState.IsRunning &&
                states.All(s => Normalize(s.MovementDirection.y) == Normalize(stateVerticalMovement)) &&
                Normalize(currentTargetActorState.MovementDirection.y) == Normalize(stateVerticalMovement)
            ) {
                var direction = Normalize(currentState.RoundPosition.y - currentTargetActorState.RoundPosition.y);

                var magnitude = currentState.IsRunning
                    ? _followerDistance * RunningSpeedUnitsPerSecond / WalkingSpeedUnitsPerSecond
                    : _followerDistance;

                RawPosition = RawPosition.But(y: currentTargetActorState.RoundPosition.y + direction * magnitude);
            }
            else {
                RawPosition += currentState.DeltaRawPosition.But(x: 0);
            }
        }

        private float Normalize(float number) {
            return number switch {
                0f => 0f,
                > 0f => 1f,
                < 0f => -1f,
                float.NaN => throw new NotSupportedException("Can't normalize float.NaN")
            };
        }

        private void UpdateAnimationFromCurrentState() {
            if (AnimatorController != null) {
                Animator.speed = currentState.IsRunning ? 1.6f : 1;
                Animator.Play($"walk-{DirectionToAnimationName(currentState.FacingDirection)}");
            }
        }

        public void Idle() {
            if (AnimatorController != null) {
                Animator.Play($"idle-{DirectionToAnimationName(FacingDirection)}");
            }
        }

        private bool AnyDirectionAxisSignMatch(Vector2 a, Vector2 b) {
            return Mathf.Sign(a.x) == Mathf.Sign(b.x) || Mathf.Sign(a.y) == Mathf.Sign(b.y);
        }

        private bool DirectionsSimilar(Vector2 a, Vector2 b) {
            const float error = 0.005f;

            return Vector2.Dot(a.normalized, b.normalized) > 1f - error;
        }

        private bool IsDiagonal(Vector2 direction) {
            return diagonals.Any(d => DirectionsSimilar(d, direction));
        }

        private string DirectionToAnimationName(Vector2 direction) {
            if (direction == Vector2.up) {
                return "up";
            }

            if (direction == Vector2.down) {
                return "down";
            }

            if (direction == Vector2.left) {
                return "left";
            }

            if (direction == Vector2.right) {
                return "right";
            }

            throw new NotImplementedException(direction.ToString());
        }
    }
}
