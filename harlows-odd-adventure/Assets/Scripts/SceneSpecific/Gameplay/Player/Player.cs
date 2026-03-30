using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(BoxCollider2D), typeof(Rigidbody2D))]
    public class Player : Actor {
        [SerializeField, GetComponent]
        private BoxCollider2D _boxCollider;

        [SerializeField, GetComponent]
        private Rigidbody2D _rigidbody;

        [Header("Movement")]
        [SerializeField, Min(0)]
        private int _walkingSpeedPixelsPerSecond;
        public float WalkingSpeedUnitsPerSecond => _walkingSpeedPixelsPerSecond * PixelLength;

        [SerializeField, Min(0)]
        private int _runningSpeedPixelsPerSecond;
        public float RunningSpeedUnitsPerSecond => _runningSpeedPixelsPerSecond * PixelLength;

        [Header("Interactions")]
        [SerializeField, Min(0f)]
        private float _interactionBoxFacingDistance;

        [SerializeField, Min(0f)]
        private float _interactionBoxFacingLength = 0.5f;

        [SerializeField, Min(0f)]
        private float _interactionBoxFacingWidth = 0.5f;

        [SerializeField, Min(0f)]
        private Vector2 _interactionBoxOffset;

        [SerializeField]
        private Observable<Character> _characterConfig = new();
        public override IReadOnlyObservable<Character> CharacterConfig => _characterConfig;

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
        
        public bool EnabledInteractions { get; set; } = true;
        public bool EnabledMovement { get; set; } = true;

        public bool CanMove => EnabledMovement;

        private RoomExit currentFrameHitRoomExit;
        private CameraBoundsSwitchTrigger currentFrameHitCameraBoundsSwitchTrigger;
        private Trigger currentFrameHitTrigger;

        private InputService input;
        private CancellationTokenSource cts;

        private Vector2 previousRawPosition;

        private SettingsModel _settingsModel;

        [Inject]
        private void Construct(SettingsModel settingsModel) {
            _settingsModel = settingsModel;
        }

        protected override void Awake() {
            base.Awake();

            previousRawPosition = RawPosition;

            input = new();
            input.Enable();

            cts = new();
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
                case Layers.CameraTrigger:
                    if (collision.gameObject.TryGetComponent(out CameraBoundsSwitchTrigger cameraTrigger)) {
                        currentFrameHitCameraBoundsSwitchTrigger = cameraTrigger;
                    }
                    else {
                        throw new MissingComponentException("GameObject on CameraTrigger layer is missing the CameraBoundsSwitchTrigger component.");
                    }
                    break;
                case Layers.Trigger:
                    if (collision.gameObject.TryGetComponent(out Trigger trigger)) {
                        currentFrameHitTrigger = trigger;
                    }
                    else {
                        throw new MissingComponentException("GameObject on Trigger layer is missing an ITrigger component.");
                    }
                    break;
            }
        }
        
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

        public bool WasTriggerHitThisFrame(out Trigger trigger) {
            trigger = currentFrameHitTrigger;

            return trigger != null;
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
            if (input.Player.Z.WasPressedThisFrame() && EnabledInteractions) {
                var position = RoundPosition + _interactionBoxOffset + _facingDirection.Value * _interactionBoxFacingDistance;
                var size = _facingDirection.Value.x == 0
                    ? new Vector2(_interactionBoxFacingWidth, _interactionBoxFacingLength)
                    : new Vector2(_interactionBoxFacingLength, _interactionBoxFacingWidth);

                var results = Physics2D.OverlapBoxAll(position, size, 0f, Layers.InteractableWallLayerMask | Layers.InteractableLayerMask);

                if (results.Length > 0) {
                    var minDistance = float.PositiveInfinity;
                    var closestIndex = 0;

                    for (int i = 0; i < results.Length; i++) {
                        var distance = Vector2.Distance(RoundPosition, results[i].transform.position);

                        if (minDistance > distance) {
                            minDistance = distance;
                            closestIndex = i;
                        }
                    }

                    if (results[closestIndex].TryGetComponent(out IInteractable interactable)) {
                        yield return Routine.WaitForSubroutine(interactable.PerformInteractionRoutine(this, cancellationToken));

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
            _isRunning.Value = (_settingsModel.AutoRun.Value && !input.Player.X.inProgress) || (!_settingsModel.AutoRun.Value && input.Player.X.inProgress);

            var movementDirection = Vector2.zero;
            var animationDirection = Vector2.zero;

            if (CanMove) {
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
            }

            // Updating animation
            var anyAnimationAxisStood = movementDirection.x == _facingDirection.Value.x || movementDirection.y == _facingDirection.Value.y;
            var facingOppositeDirectionSinceLastFrame = Vector2.Dot(movementDirection, _facingDirection) != -1;

            if (anyAnimationAxisStood && facingOppositeDirectionSinceLastFrame) {
                animationDirection = _facingDirection;
            }

            _facingDirection.Value = animationDirection;
            
            // Updating Position
            var movementSpeed = _isRunning
                ? RunningSpeedUnitsPerSecond
                : WalkingSpeedUnitsPerSecond;

            PixelPerfectMove(Time.deltaTime * movementSpeed * movementDirection, _boxCollider, Layers.WallLayerMask | Layers.InteractableWallLayerMask);

            _deltaRawPosition.Value = RawPosition - previousRawPosition;
            _movementDirection.Value = new(Normalize(DeltaRawPosition.Value.x), Normalize(DeltaRawPosition.Value.y));
        }

        public void UpdateFrameValues() {
            _isMoving.Value = previousRawPosition != RawPosition;

            previousRawPosition = RawPosition;
        }

        public void UpdateLateUpdateValues() {
            currentFrameHitRoomExit = null;
            currentFrameHitCameraBoundsSwitchTrigger = null;
            currentFrameHitTrigger = null;
        }

        public void SetCharacterConfig(Character character) { // I'm almost done here. I'll rewrite actor to open this for setting if I ever touch this code again.
            _characterConfig.Value = character;
        }

        private float Normalize(float number) {
            return number switch {
                0f => 0f,
                > 0f => 1f,
                < 0f => -1f,
                float.NaN => throw new NotSupportedException("Can't normalize float.NaN")
            };
        }

        private void OnDrawGizmosSelected () {
            var size = _facingDirection.Value.x == 0
                   ? new Vector2(_interactionBoxFacingWidth, _interactionBoxFacingLength)
                   : new Vector2(_interactionBoxFacingLength, _interactionBoxFacingWidth);
            var position = (Vector2)transform.position + _interactionBoxOffset + _facingDirection.Value * _interactionBoxFacingDistance;

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(position, size);
        }
    }
}
