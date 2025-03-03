using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class Player : Actor {
        [SerializeField, Min(0)]
        private int _walkingSpeedPixelsPerSecond;
        public float WalkingSpeedUnitsPerSecond => _walkingSpeedPixelsPerSecond * PixelLength;

        [SerializeField, Min(0)]
        private int _runningSpeedPixelsPerSecond;
        public float RunningSpeedUnitsPerSecond => _runningSpeedPixelsPerSecond * PixelLength;

        private bool _isMoving;
        public override bool IsMoving => _isMoving;

        private bool _isRunning;
        public override bool IsRunning => _isRunning;

        private Vector2 _facingDirection = Vector2.down;
        public override Vector2 FacingDirection => _facingDirection;

        private Vector2 _deltaRawPosition;
        public override Vector2 DeltaRawPosition => _deltaRawPosition;

        private Vector2 _movementDirection;
        public override Vector2 MovementDirection => _movementDirection;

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

        private Vector2 previousRawPosition;
        private bool wasMovingLastFrame;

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

            Routine.Run(PlayAnimation(cts.Token));
            Routine.Run(UpdateCurrentFrameTriggerHits(cts.Token));
        }

        private void Start() {
            previousRawPosition = RawPosition;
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

        public override ActorState GetActorState() {
            return new ActorState(this, RoundPosition, MovementDirection, DeltaRawPosition, FacingDirection, IsRunning, IsMoving);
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
                var origin = RoundPosition3D + new Vector3(0f, 0.25f) + (Vector3)FacingDirection * 0.25f;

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
            // Reading input
            _isRunning = (_settingsModel.AutoRun.Value && !input.Player.X.inProgress) || (!_settingsModel.AutoRun.Value && input.Player.X.inProgress);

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

            // Updating animation
            var anyAnimationAxisStood = movementDirection.x == _facingDirection.x || movementDirection.y == _facingDirection.y;
            var facingOppositeDirectionSinceLastFrame = Vector2.Dot(movementDirection, _facingDirection) != -1;

            if (anyAnimationAxisStood && facingOppositeDirectionSinceLastFrame) {
                animationDirection = _facingDirection;
            }

            Animator.speed = _isRunning ? 1.6f : 1;

            _facingDirection = animationDirection;
            
            // Updating Position
            var movementSpeed = IsRunning
                ? RunningSpeedUnitsPerSecond
                : WalkingSpeedUnitsPerSecond;

            PixelPerfectMove(Time.fixedDeltaTime * movementSpeed * movementDirection, BoxCollider, Layers.WallLayerMask | Layers.InteractableWallLayerMask);
            
            _deltaRawPosition = RawPosition - previousRawPosition;
            _isMoving = previousRawPosition != RawPosition;

            UpdateMovementValues();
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
                if (IsMoving != wasMovingLastFrame || FacingDirection != previousFacingDirection || MovementDirection != previousMovementDirection) {
                    if (IsMoving) {
                        Animator.Play($"walk-{GetDirectionName(FacingDirection)}");
                    }
                    else {
                        Animator.Play($"idle-{GetDirectionName(FacingDirection)}");
                    }

                    previousFacingDirection = FacingDirection;
                    previousMovementDirection = MovementDirection;
                    wasMovingLastFrame = IsMoving;
                }

                yield return Routine.NextFrame();
            }
        }

        private void UpdateMovementValues() {
            _movementDirection = new(
                Mathf.Sign(DeltaRawPosition.x) * Mathf.Ceil(Mathf.Abs(DeltaRawPosition.x)),
                Mathf.Sign(DeltaRawPosition.y) * Mathf.Ceil(Mathf.Abs(DeltaRawPosition.y))
            );

            previousRawPosition = RawPosition;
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
