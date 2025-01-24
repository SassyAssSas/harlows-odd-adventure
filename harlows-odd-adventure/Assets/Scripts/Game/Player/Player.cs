using System;
using System.Collections.Generic;
using System.Threading;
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

        public bool IsMoving { get; private set; }
        public bool IsRunning { get; private set; }
        public Vector2 FacingDirection { get; private set; }
        public Vector2 MovementDirection { get; private set; }
        public float MovementSpeed { get; private set; }
        
        private InputService input;

        private Animator _animator;

        public event Action<Player, InteractableObject> OnHitInteractableObject;
        public event Action<Player, RoomExit> OnHitRoomExitObject;

        private CancellationTokenSource cts;

        protected override void Awake() {
            base.Awake();

            input = new();
            input.Player.Z.started += OnInteractStarted;

            _animator = GetComponent<Animator>();

            cts = new();

            Routine.Run(MoveRoutine(cts.Token));
            Routine.Run(MonitorMovement(cts.Token));
        }

        private void OnDestroy() {
            input.Player.Z.started -= OnInteractStarted;

            input.Disable();
            input.Dispose();

            cts.Cancel();
            cts.Dispose();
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
            var hit = Physics2D.Raycast(transform.position, FacingDirection, 0.7f, Layers.InteractableLayerMask);

            if (hit) {
                if (hit.collider.gameObject.TryGetComponent(out InteractableObject interactableObject)) {
                    OnHitInteractableObject?.Invoke(this, interactableObject);
                }
                else {
                    throw new MissingComponentException("GameObject on interactable layer is missing the InteractableObject component.");
                }
            }
        }

        private IEnumerator<Routine> MonitorMovement(CancellationToken cancellationToken) {
            var previousPosition = Position;

            while (!cancellationToken.IsCancellationRequested) {
                var roundDirection = Vector2.zero;
                var delta = Position - previousPosition;

                if (delta.x > 0) {
                    roundDirection.x = 1f;
                }

                if (delta.x < 0) {
                    roundDirection.x = -1f;
                }

                if (delta.y > 0) {
                    roundDirection.y = 1f;
                }

                if (delta.y < 0) {
                    roundDirection.y = -1f;
                }

                MovementDirection = roundDirection;
                IsMoving = previousPosition != Position;

                previousPosition = Position;

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> MoveRoutine(CancellationToken cancellationToken) {
            var previousMovementDirection = Vector2.zero;
            var previousAnimationDirection = Vector2.down;

            while (!cancellationToken.IsCancellationRequested) { 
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
                        _animator.Play($"idle-{GetDirectionName(animationDirection)}");
                    }
                    else {
                        _animator.Play($"walk-{GetDirectionName(animationDirection)}");
                    }
                }

                _animator.speed = input.Player.X.inProgress ? 1.6f : 1;
                var movementSpeed = input.Player.X.inProgress ? _runningSpeed : _walkingSpeed;
                PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, new(0.85f, 1.25f), Layers.WallLayerMask | Layers.InteractableLayerMask);

                previousAnimationDirection = animationDirection;
                previousMovementDirection = movementDirection;

                FacingDirection = animationDirection;
                MovementSpeed = movementSpeed;
                IsRunning = input.Player.X.inProgress;

                yield return Routine.NextFrame();
            }
        }

        private string GetDirectionName(Vector2 direction) {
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
