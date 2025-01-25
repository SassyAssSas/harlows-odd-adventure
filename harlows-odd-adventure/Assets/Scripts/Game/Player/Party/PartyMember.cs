using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Animator))]
    public class PartyMember : PixelPerfectMonobehaviour {
        private Animator _animator;

        private Queue<CharacterState> _states;
        private CharacterState currentState;

        protected override void Awake() {
            base.Awake();

            _states = new();
            _animator = GetComponent<Animator>();

            currentState = new CharacterState(Vector2.zero, Vector2.down, 0f, 0f, false);
        }

        public void AppendState(CharacterState characterState) {
            _states.Enqueue(characterState);
        }

        public void NextState() {
            if (_states.TryDequeue(out CharacterState state)) {
                currentState = state;

                PixelPerfectMove(state.MovementSpeed * state.DeltaTime * state.MovementDirection);

                _animator.speed = state.IsRunning ? 1.6f : 1;
                _animator.Play($"walk-{DirectionToAnimationName(state.Direction)}");
            }
        }

        public void Idle() {
            _animator.Play($"idle-{DirectionToAnimationName(currentState.Direction)}");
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
