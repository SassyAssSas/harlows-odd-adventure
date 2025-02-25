using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class Player : PixelPerfectMonobehaviour {
        [SerializeField, Min(0)]
        private float _walkingSpeed = 3;
        public float WalkingSpeed => _walkingSpeed;

        [SerializeField, Min(0)]
        private float _runningSpeed = 6;
        public float RunningSpeed => _runningSpeed;

        public bool IsMoving { get; private set; }
        public bool IsRunning { get; private set; }
        public Vector2 FacingDirection { get; private set; }
        public Vector2 MovementDirection { get; private set; }
        public float MovementSpeed { get; private set; }

        private BoxCollider2D _boxColliderBuffer;
        private BoxCollider2D BoxCollider => this.GetComponentBuffer(ref _boxColliderBuffer);

        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);

        private SpriteRenderer _spriteRendererBuffer;
        private SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _spriteRendererBuffer);

        public Sprite Sprite => SpriteRenderer.sprite;

        private RoomExit currentFrameHitRoomExit;
        private CameraBoundsSwitchTrigger currentFrameHitCameraBoundsSwitchTrigger;

        private InputService input;
        private CancellationTokenSource cts;

        private Vector2 previousAnimationDirection;

        private SettingsModel _settingsModel;

        [Inject]
        private void Construct(SettingsModel settingsModel) {
            _settingsModel = settingsModel;
        }

        protected override void Awake() {
            base.Awake();

            input = new();
            input.Enable();

            cts = new();

            previousAnimationDirection = Vector2.down;

            FacingDirection = Vector2.down;

            Routine.Run(MonitorMovement(cts.Token));
            Routine.Run(PlayAnimation(cts.Token));
            Routine.Run(UpdateCurrentFrameTriggerHits(cts.Token));
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();

            cts.Cancel();
            cts.Dispose();
        }

        private void OnTriggerEnter2D(Collider2D collision) {
            switch (collision.gameObject.layer) {
                case Layers.Exit:
                    if (collision.gameObject.TryGetComponent(out RoomExit exit)) {
                        currentFrameHitRoomExit = exit;
                    }
                    else {
                        throw new MissingComponentException("GameObject on Exit layer is missing the RoomExit component.");
                    }
                    break;
                case Layers.Trigger:
                    if (collision.gameObject.TryGetComponent(out CameraBoundsSwitchTrigger trigger)) {
                        currentFrameHitCameraBoundsSwitchTrigger = trigger;
                    }
                    else {
                        throw new MissingComponentException("GameObject on Trigger layer is missing the Trigger component.");
                    }
                    break;
            }
        }

        public bool WasRoomExitTriggerHitThisFrame(out RoomExit exit) {
            exit = currentFrameHitRoomExit;

            return exit != null;
        }

        public bool WasCameraBoundsSwitchTriggerHitThisFrame(out CameraBoundsSwitchTrigger trigger) {
            trigger = currentFrameHitCameraBoundsSwitchTrigger;

            return trigger != null;
        }

        public IEnumerator<Routine> AttemptInteractRoutine(CancellationToken cancellationToken) {
            if (input.Player.Z.WasPressedThisFrame()) {
                var boxSize = new Vector2(0.5f, 0.5f);
                var origin = RoundPosition + new Vector3(0f, 0.25f) + (Vector3)FacingDirection * 0.25f;

                var hit = Physics2D.OverlapBox(origin, boxSize, 0f, Layers.InteractableWallLayerMask | Layers.InteractableLayerMask);

                if (hit) {
                    if (hit.gameObject.TryGetComponent(out IInteractable interactable)) {
                        yield return Routine.WaitForSubroutine(interactable.PerformInteractionRoutine(cancellationToken));

                        yield return Routine.NextFrame();
                    }
                    else {
                        throw new MissingComponentException("GameObject on interactable layer is missing an IInteractable component.");
                    }
                }
            }
        }

        public void AttemptMove() {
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

            var isRunning = (_settingsModel.AutoRun.Value && !input.Player.X.inProgress) || (!_settingsModel.AutoRun.Value && input.Player.X.inProgress);

            Animator.speed = isRunning ? 1.6f : 1;
            var movementSpeed = isRunning ? _runningSpeed : _walkingSpeed;

            PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, BoxCollider, Layers.WallLayerMask | Layers.InteractableWallLayerMask);

            previousAnimationDirection = animationDirection;

            FacingDirection = animationDirection;
            MovementSpeed = movementSpeed;
            IsRunning = isRunning;
        }

        private IEnumerator<Routine> UpdateCurrentFrameTriggerHits(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                currentFrameHitRoomExit = null;
                currentFrameHitCameraBoundsSwitchTrigger = null;

                yield return Routine.WaitForPlayerLoopTiming(PlayerLoopTiming.PostLateUpdate);
            }
        }

        private IEnumerator<Routine> PlayAnimation(CancellationToken cancellationToken) {
            var previousMovementDirection = Vector2.zero;
            var previousFacingDirection = Vector2.down;

            while (!cancellationToken.IsCancellationRequested) {
                if (FacingDirection != previousFacingDirection || MovementDirection != previousMovementDirection) {
                    if (MovementDirection == Vector2.zero) {
                        Animator.Play($"idle-{GetDirectionName(FacingDirection)}");
                    }
                    else {
                        Animator.Play($"walk-{GetDirectionName(FacingDirection)}");
                    }

                    previousFacingDirection = FacingDirection;
                    previousMovementDirection = MovementDirection;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> MonitorMovement(CancellationToken cancellationToken) {
            var previousPosition = RawPosition;

            while (!cancellationToken.IsCancellationRequested) {
                var roundDirection = Vector2.zero;
                var delta = RawPosition - previousPosition;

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
                IsMoving = MovementDirection != Vector2.zero;

                previousPosition = RawPosition;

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
