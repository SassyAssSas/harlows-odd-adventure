using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-shooting-worms", menuName = "Project/Encounters/Attack/Cameras/Shooting Worms")]
    public class CameraShootingWormsAttackStrategy : RewindableAttackStrategy {
        [Header("Bullets")]
        [SerializeField]
        private Bullet _boxPrefab;

        [SerializeField]
        private Bullet _lightningPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _boxHorizontalSpawnPositionOffset;

        [SerializeField, Min(0f)]
        private float _lightningsShootAreasHorizontalDistance;

        [SerializeField, Min(0f)]
        private Vector2 _lightningsShootAreasSize;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstWormSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _wormsSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _boxesSpawnDelaySeconds;

        [Header("Worm Properties")]
        [SerializeField, Min(2)]
        private int _boxesPerWorm;

        [SerializeField, Min(0f)]
        private float _wormMaxBoxSize;

        [SerializeField, Min(0f)]
        private float _wormMinBoxSize;

        [SerializeField, Min(0f)]
        private float _wormBoxRotationOffset;

        [Header("Box Movement")]
        [SerializeField, Min(0f)]
        private float _boxMoveInTimeSeconds;

        [SerializeField, Min(0f)]
        private float _boxRestShakeMovementTimeSeconds;

        [SerializeField, Min(0f)]
        private float _boxRestShakeDistance;

        [SerializeField, Min(0f)]
        private float _boxRestShakeCyclesAmount;

        [Header("Box Rotation")]
        [SerializeField, Min(0f)]
        private float _boxRestRotationSpeed;

        [SerializeField, Min(0f)]
        private float _boxChargeRotationSpeed;

        [Header("Lightnings Bursts")]
        [SerializeField, Min(1)]
        private int _lightningLayersPerBurst;

        [SerializeField, Min(2)]
        private int _lightningsPerLayer;

        [SerializeField, Min(0f)]
        private float _lightningsAngleDistance;

        [Header("Lightnings Movement")]
        [SerializeField, Min(0f)]
        private float _lightningMinInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _lightningMaxInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _lightningMaxMovementSpeed;

        [SerializeField, Min(0f)]
        private float _lightningMovementSpeedAcceleration;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _rowsAmount = 1;

        [SerializeField, Min(0f)]
        private float _weightsCost;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _lightningFadeInTimeSeconds;

        private List<Lightning> lightnings;
        private List<Box> boxes;
        private Stack<State> states;

        protected override IEnumerator<Routine> OnPerformRewindableAttackRoutine(CancellationToken cancellationToken) {
            lightnings = new();
            boxes = new();
            states = new();

            yield return Routine.WaitForAll(
                SpawnBulletsRoutine(cancellationToken),
                HandleLightningsRoutine(cancellationToken)
            );
        }

        protected override void OnAttackFinished() {
            lightnings.ClearAndDispose();
            boxes.ClearAndDispose();
        }
        
        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstWormSpawnDelaySeconds, cancellationToken);

            var weights = new WeightsFairnessSystem(_rowsAmount, _weightsCost);
            var sign = RandomEx.Sign;

            while (!cancellationToken.IsCancellationRequested) {
                var rowId = weights.GetRandomIdAndRecalculateWeights();
                var center = DodgeBox.RoundPosition + new Vector2(sign * _lightningsShootAreasHorizontalDistance, 0f);
                
                var targetPosition = RandomEx.GetPositionWithinBoundsRows(center, _lightningsShootAreasSize, _rowsAmount, rowId);
                var startPosition = targetPosition + new Vector2(sign * _boxHorizontalSpawnPositionOffset, 0f);

                Routine.Run(SpawnWormRoutine(startPosition, targetPosition, sign, cancellationToken));

                sign = -sign;

                yield return Routine.WaitForSeconds(_wormsSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnWormRoutine(Vector2 startPosition, Vector2 targetPosition, float sign, CancellationToken cancellationToken) {
            var angle = RandomEx.Angle;

            for (int i = 0; i < _boxesPerWorm; i++) {
                var scale = Mathf.Lerp(_wormMaxBoxSize, _wormMinBoxSize, (i + 1f) / _boxesPerWorm);
                
                var bullet = Instantiate(_boxPrefab, startPosition, Quaternion.Euler(0f, 0f, angle + _wormBoxRotationOffset * i));
                bullet.SetLocalScale(scale);
                bullet.SortingOrder -= i;
                bullet.FlipX = sign > 0f;

                var box = new Box(bullet, startPosition, targetPosition, sign);

                boxes.Add(box);

                Routine.Run(HandleBoxRoutine(box, i == 0, cancellationToken));

                yield return Routine.WaitForSeconds(_boxesSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBoxRoutine(Box box, bool spawnLightnings, CancellationToken cancellationToken) {
            var rotationSpeed = _boxChargeRotationSpeed;

            var defaultSize = box.Bullet.transform.localScale.x;
            var expandedSize = defaultSize * 1.25f; 

            var firstPosition = box.TargetPosition + new Vector2(-box.Sign * _boxRestShakeDistance, 0f);
            var secondPosition = box.TargetPosition + new Vector2(box.Sign * _boxRestShakeDistance, 0f);

            yield return Routine.DoOverCustomScaledTime(_boxMoveInTimeSeconds, cancellationToken, GetAttackTimeScale, (t) => {
                var position = Vector2.Lerp(box.StartPosition, firstPosition, Easing.InOutSine(t));
                var rotation = box.Bullet.Rotation + AttackScaledDeltaTime * rotationSpeed;

                box.Bullet.SetRawPositionAndRotation(position, rotation);
            });

            yield return Routine.DoOverCustomScaledTime(0.15f, cancellationToken, GetAttackTimeScale, (t) => {
                var scale = Mathf.Lerp(defaultSize, expandedSize, Easing.InOutSine(t));
                var rotation = box.Bullet.Rotation + AttackScaledDeltaTime * rotationSpeed;

                box.Bullet.Rotation = rotation;
                box.Bullet.SetLocalScale(scale);
            });

            if (spawnLightnings) {
                 SpawnLightnings(box.Bullet.RawPosition, cancellationToken);
            }

            yield return Routine.DoOverCustomScaledTime(0.15f, cancellationToken, GetAttackTimeScale, (t) => {
                var scale = Mathf.Lerp(expandedSize, defaultSize, Easing.InOutSine(t));
                var rotation = box.Bullet.Rotation + AttackScaledDeltaTime * rotationSpeed;

                box.Bullet.Rotation = rotation;
                box.Bullet.SetLocalScale(scale);
            });

            for (int i = 0; i < _boxRestShakeCyclesAmount; i++) {
                yield return Routine.DoOverCustomScaledTime(_boxRestShakeMovementTimeSeconds, cancellationToken, GetAttackTimeScale, (t) => {
                    var position = Vector2.Lerp(firstPosition, secondPosition, Easing.InOutSine(t));
                    var rotation = box.Bullet.Rotation + AttackScaledDeltaTime * rotationSpeed;

                    box.Bullet.SetRawPositionAndRotation(position, rotation);
                });

                yield return Routine.DoOverCustomScaledTime(_boxRestShakeMovementTimeSeconds, cancellationToken, GetAttackTimeScale, (t) => {
                    var position = Vector2.Lerp(secondPosition, firstPosition, Easing.InOutSine(t));
                    var rotation = box.Bullet.Rotation + AttackScaledDeltaTime * rotationSpeed;

                    box.Bullet.SetRawPositionAndRotation(position, rotation);
                });
            }

            yield return Routine.DoOverCustomScaledTime(_boxMoveInTimeSeconds, cancellationToken, GetAttackTimeScale, (t) => {
                var position = Vector2.Lerp(firstPosition, box.StartPosition, Easing.InOutSine(t));
                var rotation = box.Bullet.Rotation + AttackScaledDeltaTime * rotationSpeed;

                box.Bullet.SetRawPositionAndRotation(position, rotation);
            });
        }

        private void SpawnLightnings(Vector2 position, CancellationToken cancellationToken) {
            var soulDirection = Soul.RawPosition - position;

            for (int i = 0; i < _lightningLayersPerBurst; i++) {
                var initialMovementSpeed = Mathf.Lerp(_lightningMaxInitialMovementSpeed, _lightningMinInitialMovementSpeed, (i + 1f) / _lightningLayersPerBurst);
                var amount = i % 2 == 0
                    ? _lightningsPerLayer
                    : _lightningsPerLayer - 1;

                var startDirection = Quaternion.Euler(0f, 0f, amount * -_lightningsAngleDistance / 2f) * soulDirection;

                for (int j = 0; j < amount; j++) {
                    var direction = Quaternion.Euler(0f, 0f, _lightningsAngleDistance * j) * startDirection;

                    var bullet = Instantiate(_lightningPrefab, position, new());
                    bullet.transform.up = direction;
                    bullet.SortingOrder = 5;

                    Routine.Run(bullet.FadeInRoutine(_lightningFadeInTimeSeconds, cancellationToken));

                    var lightning = new Lightning(bullet, initialMovementSpeed);

                    lightnings.Add(lightning);
                }
            }
        }

        private IEnumerator<Routine> HandleLightningsRoutine(CancellationToken cancelltionToken) {
            while (!cancelltionToken.IsCancellationRequested) {
                foreach (var lightning in lightnings) {
                    lightning.MovementSpeed += AttackScaledDeltaTime * _lightningMovementSpeedAcceleration;
                    if (lightning.MovementSpeed > _lightningMaxMovementSpeed) {
                        lightning.MovementSpeed = _lightningMaxMovementSpeed;
                    }

                    lightning.Bullet.RawPosition3D += AttackScaledDeltaTime * lightning.MovementSpeed * lightning.Bullet.transform.up;
                }
                
                yield return Routine.NextFrame();
            }
        }

        protected override void SaveState() {
            var boxesStates = boxes.Select(box => new BoxState(box)).ToArray();
            var lightningsStates = lightnings.Select(lightning => new LightningState(lightning)).ToArray();

            states.Push(new State(boxesStates, lightningsStates));
        }

        protected override IEnumerator<Routine> RewindRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            State state = null;

            while (states.Count != 0 && !cancellationToken.IsCancellationRequested) {
                elapsedTime += Time.deltaTime;

                var ratio = elapsedTime / Time.fixedDeltaTime;
                var calls = Mathf.FloorToInt(ratio);
                var rest = ratio - calls;

                elapsedTime -= Time.fixedDeltaTime * calls;

                for (int i = 0; i < calls; i++) {
                    states.TryPop(out state);
                }
                
                if (state != null) {
                    if (states.TryPeek(out State nextState)) {
                        var interpolatedBoxStates = new BoxState[nextState.BoxesStates.Length];

                        for (int i = 0; i < interpolatedBoxStates.Length; i++) {
                            interpolatedBoxStates[i] = BoxState.Lerp(state.BoxesStates[i], nextState.BoxesStates[i], rest);
                        }

                        ApplyStatesAndDisposeExcess(boxes, interpolatedBoxStates);
                        ApplyStatesAndDisposeExcess(lightnings, state.LightningsStates);
                    }
                    else {
                        ApplyStatesAndDisposeExcess(boxes, state.BoxesStates);
                        ApplyStatesAndDisposeExcess(lightnings, state.LightningsStates);
                    }
                }
                
                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            var left = new Bounds(dodgeBox.transform.position + new Vector3(-_lightningsShootAreasHorizontalDistance, 0f), _lightningsShootAreasSize);
            var right = new Bounds(dodgeBox.transform.position + new Vector3(_lightningsShootAreasHorizontalDistance, 0f), _lightningsShootAreasSize);

            Gizmos.DrawWireCube(left.center, left.size);
            Gizmos.DrawWireCube(right.center, right.size);

            Gizmos.color = Color.yellow;

            var leftFrom = new Vector3(left.max.x, left.max.y + 0.1f);
            var leftTo = leftFrom + new Vector3(-_boxHorizontalSpawnPositionOffset, 0f);

            Gizmos.DrawLine(leftFrom, leftTo);

            var rightFrom = new Vector3(right.min.x, right.max.y + 0.1f);
            var rightTo = rightFrom + new Vector3(_boxHorizontalSpawnPositionOffset, 0f);

            Gizmos.DrawLine(rightFrom, rightTo);

            GizmosEx.DrawMarker(leftTo);
            GizmosEx.DrawMarker(rightTo);
        }

        private class Box : System.IDisposable {
            public Bullet Bullet { get; }
            public Vector2 StartPosition { get; }
            public Vector2 TargetPosition { get; }
            public float Sign { get; }

            public Box(Bullet bullet, Vector2 startPosition, Vector2 targetPosition, float sign) {
                Bullet = bullet;
                StartPosition = startPosition;
                TargetPosition = targetPosition;
                Sign = sign;
            }

            public void Dispose() {
                Destroy(Bullet.gameObject);
            }
        }

        private class BoxState : IAttackObjectState<Box> {
            public Vector2 Position { get; }
            public float Rotation { get; }
            public float Alpha { get; }
            public float Scale { get; }

            public BoxState(Vector2 position, float rotation, float alpha, float scale) {
                Position = position;
                Rotation = rotation;
                Alpha = alpha;
                Scale = scale;
            }

            public BoxState(Box box) {
                Position = box.Bullet.RawPosition;
                Rotation = box.Bullet.Rotation;
                Alpha = box.Bullet.Alpha;
                Scale = box.Bullet.transform.localScale.x;
            }

            public void Apply(Box box) {
                box.Bullet.SetRawPositionAndRotation(Position, Rotation);
                box.Bullet.Alpha = Alpha;
                box.Bullet.SetLocalScale(Scale);
            }

            public static BoxState Lerp(BoxState from, BoxState to, float t) {
                var position = Vector2.Lerp(from.Position, to.Position, t);
                var rotation = Mathf.LerpAngle(from.Rotation, to.Rotation, t);
                var alpha = Mathf.Lerp(from.Alpha, to.Alpha, t);
                var scale = Mathf.Lerp(from.Scale, to.Scale, t);

                return new BoxState(position, rotation, alpha, scale);
            }
        }

        private class Lightning : System.IDisposable {
            public Bullet Bullet { get; }
            public float MovementSpeed { get; set; }

            public Lightning(Bullet bullet, float movementSpeed) {
                Bullet = bullet;
                MovementSpeed = movementSpeed;
            }

            public void Dispose() {
                Destroy(Bullet.gameObject);
            }
        }

        private class LightningState : IAttackObjectState<Lightning> {
            public Vector2 Position { get; }
            public float Alpha { get; }

            public LightningState(Vector2 position, float alpha) {
                Position = position;
                Alpha = alpha;
            }
            
            public LightningState(Lightning lightning) {
                Position = lightning.Bullet.RawPosition;
                Alpha = lightning.Bullet.Alpha;
            }

            public void Apply(Lightning lightning) {
                lightning.Bullet.RawPosition = Position;
                lightning.Bullet.Alpha = Alpha;
            }
        }

        private class State {
            public BoxState[] BoxesStates { get; }
            public LightningState[] LightningsStates { get; }

            public State(BoxState[] boxesStates, LightningState[] lightningsStates) {
                BoxesStates = boxesStates;
                LightningsStates = lightningsStates;
            }
        }
    }
}
