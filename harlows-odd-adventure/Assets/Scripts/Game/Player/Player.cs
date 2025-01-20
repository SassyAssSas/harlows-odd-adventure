using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Animator))]
    public class Player : PixelPerfectMonobehaviour {
        [SerializeField, Min(0)]
        private float _walkingSpeed = 3;

        [SerializeField, Min(0)]
        private float _runningSpeed = 6;

        public bool IsMoving { get; set; }
        public bool IsRunning { get; set; }

        private InputService input;

        private Animator _animator;

        private Vector2 facingDirection;

        public event Action<Player, InteractableObject> OnHitInteractableObject;
        public event Action<Player, RoomExit> OnHitRoomExitObject;

        protected override void Awake() {
            base.Awake();

            input = new();
            input.Player.Z.started += OnInteractStarted;
            
            _animator = GetComponent<Animator>();

            Routine.Run(MoveRoutine);
        }

        private void OnDestroy() {
            input.Player.Z.started -= OnInteractStarted;

            input.Disable();
            input.Dispose();
        }

        public void EnableInput() {
            input.Enable();
        }

        public void DisableInput() {
            input.Disable();
        }

        public void OnTriggerEnter2D(Collider2D collision) {
            if (collision.gameObject.layer == Layers.TriggerLayer) {
                if (collision.gameObject.TryGetComponent(out RoomExit trigger)) {
                    OnHitRoomExitObject?.Invoke(this, trigger);
                }
                else {
                    throw new MissingComponentException("GameObject on trigger layer is missing the RoomExit component.");
                }
            }
        }

        public void OnInteractStarted(InputAction.CallbackContext context) {
            var hit = Physics2D.Raycast(transform.position, facingDirection, 0.7f, Layers.InteractableLayerMask);

            if (hit) {
                if (hit.collider.gameObject.TryGetComponent(out InteractableObject interactableObject)) {
                    OnHitInteractableObject?.Invoke(this, interactableObject);
                }
                else {
                    throw new MissingComponentException("GameObject on interactable layer is missing the InteractableObject component.");
                }
            }
        }

        public IEnumerator<Routine> MoveRoutine() {
            var previousMovementDirection = Vector2.zero;
            var previousAnimationDirection = Vector2.down;

            while (true) { 
                // Replicating DFC's movement system
                var movementDirection = Vector2.zero;
                var animationDirection = Vector2.zero;

                if (input.Player.MoveDown.inProgress) {
                    movementDirection.y = -1;
                    animationDirection = Vector2.down;
                }

                if (input.Player.MoveRight.inProgress) {
                    movementDirection.x = 1;
                    animationDirection = Vector2.right;
                }

                if (input.Player.MoveUp.inProgress) {
                    movementDirection.y = 1;
                    animationDirection = Vector2.up;
                }

                if (input.Player.MoveLeft.inProgress) {
                    movementDirection.x = -1;
                    animationDirection = Vector2.left;
                }

                if ((movementDirection.x == previousAnimationDirection.x || movementDirection.y == previousAnimationDirection.y) 
                    && Vector2.Dot(movementDirection, previousAnimationDirection) != -1
                ) {
                    animationDirection = previousAnimationDirection;
                }

                if (animationDirection != previousAnimationDirection || movementDirection != previousMovementDirection) {
                    if (movementDirection == Vector2.zero) {
                        _animator.Play($"Idle{GetDirectionName(animationDirection)}");
                    }
                    else {
                        _animator.Play($"Walk{GetDirectionName(animationDirection)}");
                    }
                }

                _animator.speed = input.Player.X.inProgress ? 1.6f : 1;
                var movementSpeed = input.Player.X.inProgress ? _runningSpeed : _walkingSpeed;

                IsMoving = movementDirection != Vector2.zero;
                IsRunning = input.Player.X.inProgress;

                PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, new(0.85f, 1.25f), Layers.WallLayerMask | Layers.InteractableLayerMask);

                previousAnimationDirection = animationDirection;
                previousMovementDirection = movementDirection;

                facingDirection = animationDirection;

                yield return Routine.NextFrame();
            }
        }

        private string GetDirectionName(Vector2 direction) {
            if (direction == Vector2.up) {
                return "Top";
            }

            if (direction == Vector2.down) {
                return "Down";
            }

            if (direction == Vector2.left) {
                return "Left";
            }

            if (direction == Vector2.right) {
                return "Right";
            }
            
            throw new System.NotImplementedException(direction.ToString());
        }
    }
}
