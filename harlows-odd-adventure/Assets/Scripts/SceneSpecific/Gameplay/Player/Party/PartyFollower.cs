using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class PartyFollower : Actor {
        [SerializeField, Min(0)]
        private int _walkingSpeedPixelsPerSecond;
        public float WalkingSpeedUnitsPerSecond => _walkingSpeedPixelsPerSecond * PixelLength;

        [SerializeField, Min(0)]
        private int _runningSpeedPixelsPerSecond;
        public float RunningSpeedUnitsPerSecond => _runningSpeedPixelsPerSecond * PixelLength;

        [SerializeField, Min(0)]
        private float _followerDistance = 1f;

        private Observable<bool> _isMoving = new();
        public override IReadOnlyObservable<bool> IsMoving => _isMoving;

        private Observable<bool> _isRunning = new();
        public override IReadOnlyObservable<bool> IsRunning => _isRunning;

        private Observable<Vector2> _facingDirection = new(Vector2.down);
        public override IReadOnlyObservable<Vector2> FacingDirection => _facingDirection;

        private Observable<Vector2> _deltaRawPosition = new();
        public override IReadOnlyObservable<Vector2> DeltaRawPosition => _deltaRawPosition;

        private Observable<Vector2> _movementDirection = new();
        public override IReadOnlyObservable<Vector2> MovementDirection => _movementDirection;

        private Observable<Character> _characterConfig = new();
        public override IReadOnlyObservable<Character> CharacterConfig => _characterConfig;

        private Queue<ActorState> states = new();
        private ActorState currentState;

        private Vector2 previousRawPosition;

        public override ActorState GetActorState() {
            return new ActorState(this, RoundPosition, _movementDirection, _deltaRawPosition, _facingDirection, _isRunning, _isMoving);
        }

        public override void FaceDirection(Vector2 direction) {
            _facingDirection.Value = direction;
        }

        public void Warp(Vector2 position) {
            RawPosition = position;
            previousRawPosition = position;
        }

        public void SetIsMoving(bool value) {
            _isMoving.Value = value;
        }

        public void SetCharacterConfig(Character characterConfig) {
            _characterConfig.Value = characterConfig;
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

                _isMoving.Value = currentState.Actor.IsMoving.Value;
                _isRunning.Value = currentState.IsRunning;
                _deltaRawPosition.Value = RawPosition - previousRawPosition;
                _facingDirection.Value = currentState.FacingDirection;
                _movementDirection.Value = currentState.MovementDirection;

                previousRawPosition = RawPosition;
            }
        }
        
        private void UpdatePositionFromCurrentState() {
            var currentTargetActorState = currentState.Actor.GetActorState();

            var stateHorizontalMovement = currentState.MovementDirection.x;
            var stateVerticalMovement = currentState.MovementDirection.y;

            var allIsRunningMatch = currentTargetActorState.IsRunning == currentState.IsRunning && states.All(s => s.IsRunning == currentState.IsRunning);

            if (allIsRunningMatch &&
                states.All(s => s.MovementDirection.x == stateHorizontalMovement) &&
                currentTargetActorState.MovementDirection.x == stateHorizontalMovement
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

            if (allIsRunningMatch &&
                states.All(s => s.MovementDirection.y == stateVerticalMovement) &&
                currentTargetActorState.MovementDirection.y == stateVerticalMovement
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
    }
}
