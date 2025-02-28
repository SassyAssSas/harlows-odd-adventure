using System;
using System.Collections.Generic;
using UnityEngine;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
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
        private CharacterState currentState = new CharacterState(Vector2.zero, Vector3.down, Vector2.down, false);

        private bool movedLastFrame;

        private Player _player;

        [Inject]
        private void Construct(Player player) {
            _player = player;
        }

        public void ClearStates() {
            _states.Clear();
        }

        public void AppendState(CharacterState characterState) {
            _states.Enqueue(characterState);
        }

        public void NextState() {
            if (_states.TryDequeue(out CharacterState state)) {
                if (AnimatorController != null) {
                    Animator.speed = state.IsRunning ? 1.6f : 1;
                    Animator.Play($"walk-{DirectionToAnimationName(state.AnimationDirection)}");
                }

                if (Mathf.Sign(_player.MovementDirection.x) == Mathf.Sign(state.MovementDirection.x)) {
                    SetRawPosition(RoundPosition + _player.RoundPositionDelta.But(y: 0, z: 0));
                }
                else {
                    SetRawPosition(state.RoundPosition);
                }

                if (Mathf.Sign(_player.MovementDirection.y) == Mathf.Sign(state.MovementDirection.y)) {
                    SetRawPosition(RoundPosition + _player.RoundPositionDelta.But(x: 0, z: 0));
                }
                else {
                    SetRawPosition(state.RoundPosition);
                }

                currentState = state;
            }
        }

        public void Idle() {
            if (AnimatorController != null) {
                Animator.Play($"idle-{DirectionToAnimationName(currentState.AnimationDirection)}");
            }

            movedLastFrame = false;
        }

        public void Move(Vector3 movement, Vector2 facingDirection, bool isRunning) {
            SetRawPosition(RoundPosition + movement);

            var movingThisFrame = movement != Vector3.zero;

            Animator.speed = isRunning ? 1.6f : 1;

            if (movedLastFrame && !movingThisFrame) {
                Animator.Play($"idle-{DirectionToAnimationName(facingDirection)}");
            }
            else if (!movedLastFrame && movingThisFrame) {
                Animator.Play($"walk-{DirectionToAnimationName(facingDirection)}");
            }

            movedLastFrame = !movingThisFrame;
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
