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

        private void UpdatePositionFromCurrentState() {
            var currentTargetActorState = currentState.Actor.GetActorState();

            if (!states.Any(s => !DirectionsSimilar(s.MovementDirection, currentTargetActorState.MovementDirection)) &&
                AnyDirectionAxisSignMatch(currentTargetActorState.MovementDirection, currentState.MovementDirection) &&
                currentTargetActorState.IsRunning == currentState.IsRunning
            ) {
                var direction = (currentState.RoundPosition - currentTargetActorState.RoundPosition).normalized;

                if (IsDiagonal(direction)) {
                    direction = new Vector2(Mathf.Sign(direction.x) * _followerDistance, Mathf.Sign(direction.y) * _followerDistance);
                }

                var magnitude = currentState.IsRunning
                    ? _followerDistance * RunningSpeedUnitsPerSecond / WalkingSpeedUnitsPerSecond
                    : _followerDistance;

                RawPosition = currentTargetActorState.RoundPosition + direction * magnitude; // OH YEAAHHH
            }
            else {
                RawPosition += currentState.DeltaRawPosition;
            }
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
