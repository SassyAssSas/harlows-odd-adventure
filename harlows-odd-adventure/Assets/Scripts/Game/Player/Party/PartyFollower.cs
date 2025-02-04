using System;
using System.Collections.Generic;
using UnityEngine;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Animator))]
    public class PartyFollower : PixelPerfectMonobehaviour {
        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);
        public RuntimeAnimatorController AnimatorController {
            get => Animator.runtimeAnimatorController;
            set {
                Animator.runtimeAnimatorController = value;

                Idle();
            }
        }

        private readonly Queue<CharacterState> _states = new();
        private CharacterState currentState = new CharacterState(Vector2.zero, Vector2.down, 0f, 0f, false);

        public void ClearStates() {
            _states.Clear();
        }

        public void AppendState(CharacterState characterState) {
            _states.Enqueue(characterState);
        }

        public void NextState() {
            if (_states.TryDequeue(out CharacterState state)) {
                currentState = state;

                PixelPerfectMove(state.MovementSpeed * state.DeltaTime * state.MovementDirection);

                if (AnimatorController != null) {
                    Animator.speed = state.IsRunning ? 1.6f : 1;
                    Animator.Play($"walk-{DirectionToAnimationName(state.Direction)}");
                }
            }
        }

        public void Idle() {
            if (AnimatorController != null) {
                Animator.Play($"idle-{DirectionToAnimationName(currentState.Direction)}");
            }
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
