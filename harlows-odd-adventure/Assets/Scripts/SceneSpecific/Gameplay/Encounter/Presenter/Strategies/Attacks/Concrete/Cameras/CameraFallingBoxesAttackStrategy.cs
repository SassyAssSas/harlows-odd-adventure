using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-falling-shooting-boxes", menuName = "Project/Encounters/Attack/Cameras/Falling Shooting Boxes")]
    public class CameraFallingBoxesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _boxPrefab;

        [SerializeField]
        private Bullet _lightningPrefab;

        [SerializeField]
        private RecordSign _recordSignPrefab;

        [SerializeField]
        private WarningRay _warningRayPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnAreaVerticalDistance;

        [SerializeField, Min(0f)]
        private Vector2 _spawnAreaExtents;

        [Header("Box Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _boxSpawnDelaySeconds;

        [Header("Lightnings Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstLightningsBatchSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _lightningsBatchSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _lightningsBatchLayerSpawnDelaySeconds;

        [Header("Fairness")]
        [SerializeField, Min(2)]
        private int _columnsAmount;

        [Header("Box Movement")]
        [SerializeField, Min(0f)]
        private float _boxMovementSpeed;

        [SerializeField, Min(0f)]
        private float _boxHorizontalMovementMaxDirectionBias;

        [Header("Box Rotation")]
        [SerializeField, Min(0f)]
        private float _boxInitialRotationSpeed;

        [SerializeField, Min(0f)]
        private float _boxMaxRotationSpeed;

        [SerializeField, Min(0f)]
        private float _boxRotationSpeedAcceleration;

        [Header("Lightnings Spawning")]
        [SerializeField, Min(1)]
        private int _lightningsAngleBias;

        [Header("Lightnings Movement")]
        [SerializeField, Min(0f)]
        private float _lightningsMinInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _lightningsMaxInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _lightningsMaxMovementSpeed;

        [SerializeField, Min(0f)]
        private float _lightningsMovementSpeedAcceleration;
        
        [Header("Visuals")]
        [SerializeField]
        private float _boxMaxScale;

        [SerializeField]
        private float _boxDefaultScale;

        [SerializeField]
        private float _boxSpawnAnimationTimeSeconds;

        private List<Box> boxes;
        private List<LightningsBatch> lightningsBatches;

        private List<State> states;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            boxes = new();
            lightningsBatches = new();
            states = new();

            var recordSign = Instantiate(_recordSignPrefab);
            recordSign.MoveToDodgeBoxCorner(DodgeBox);
            recordSign.RecordAndResetFlicker(cancellationToken);

            yield return Routine.WaitForAll(
                SpawnBoxesRoutine(cancellationToken)
            );

            foreach (var box in boxes) {
                Destroy(box.Bullet.gameObject);
            }
            boxes.Clear();

            foreach (var batch in lightningsBatches) {
                batch.Destroy();
            }
            lightningsBatches.Clear();

            Destroy(recordSign.gameObject);

            states.Clear();
        }

        protected IEnumerator<Routine> SpawnBoxesRoutine(CancellationToken cancellationToken) {
            var fairnessSystem = new WeightsFairnessSystem(_columnsAmount, 1f);
            var columnWidth = _spawnAreaExtents.x * 2 / _columnsAmount;

            var warningRay = Instantiate(_warningRayPrefab);

            while (!cancellationToken.IsCancellationRequested) {
                var columnId = fairnessSystem.GetRandomIdAndRecalculateWeights();

                var x = DodgeBox.RawPosition.x - _spawnAreaExtents.x + Random.Range(0f, columnWidth) + columnWidth * columnId;
                var y = DodgeBox.RawPosition.y + _spawnAreaVerticalDistance + Random.Range(-_spawnAreaExtents.y, _spawnAreaExtents.y);

                var position = new Vector3(x, y);
                var rotation = RandomEx.Rotation2D;

                var movementDirection = new Vector2(Random.Range(-_boxHorizontalMovementMaxDirectionBias, _boxHorizontalMovementMaxDirectionBias), -1f);

                yield return Routine.WaitForSubroutine(warningRay.ShowRoutine(position, 1f, Vector2.SignedAngle(Vector2.up, movementDirection), _boxSpawnDelaySeconds, cancellationToken));

                var bullet = Instantiate(_boxPrefab, position, rotation);
                
                var box = new Box(bullet, movementDirection);

                boxes.Add(box);

                Routine.Run(HandleBoxRoutine(box, cancellationToken));
            }

            Destroy(warningRay.gameObject);
        }

        private IEnumerator<Routine> HandleBoxRoutine(Box box, CancellationToken cancellationToken) {
            Routine.Run(AnimateBoxSpawnRoutine(box, cancellationToken));
            Routine.Run(SpawnLightningsRoutine(box, cancellationToken));

            var rotationDirection = Mathf.Sign(box.MovementDirection.x);

            var rotationSpeed = _boxInitialRotationSpeed * rotationDirection;

            while (!cancellationToken.IsCancellationRequested) {
                rotationSpeed += Time.deltaTime * _boxRotationSpeedAcceleration * rotationDirection;
                if (rotationSpeed > _boxMaxRotationSpeed) {
                    rotationSpeed = _boxMaxRotationSpeed;
                }

                var position = box.Bullet.RawPosition + Time.deltaTime * _boxMovementSpeed * box.MovementDirection;
                var rotation = box.Bullet.transform.eulerAngles.z + Time.deltaTime * rotationSpeed;

                box.Bullet.SetRawPositionAndRotation(position, rotation);

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateBoxSpawnRoutine(Box box, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_boxSpawnAnimationTimeSeconds, cancellationToken, (t) => {
                box.Bullet.Alpha = Easing.InSine(t);
                box.Bullet.SetLocalScale(Mathf.Lerp(_boxMaxScale, _boxDefaultScale, t));
            });
        }

        private IEnumerator<Routine> SpawnLightningsRoutine(Box box, CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstLightningsBatchSpawnDelaySeconds, cancellationToken);

            
        }

        private IEnumerator<Routine> HandleLightningsBatchRoutine(LightningsBatch batch, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                batch.MovementSpeed += Time.deltaTime * _lightningsMovementSpeedAcceleration;
                if (batch.MovementSpeed > _lightningsMaxMovementSpeed) {
                    batch.MovementSpeed = _lightningsMaxMovementSpeed;
                }

                batch.Distance += Time.deltaTime * batch.MovementSpeed;
                batch.UpdateBullets();

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var bounds = new Bounds(dodgeBox.transform.position + new Vector3(0f, _spawnAreaVerticalDistance), _spawnAreaExtents * 2f);

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(bounds.center, bounds.size);

            Gizmos.color = Color.yellow;

            var columnWidth = _spawnAreaExtents.x * 2 / _columnsAmount;

            for (int i = 0; i < _columnsAmount; i++) {
                Gizmos.DrawLine(bounds.min + new Vector3(columnWidth * i, 0f), bounds.min + new Vector3(columnWidth * i, _spawnAreaExtents.y * 2));
            } 
        }

        private class Box {
            public Bullet Bullet { get; }
            public Vector2 MovementDirection { get; }

            public float Angle { get; set; }

            public Box(Bullet bullet, Vector2 movementDirection, float angle = 0f) {
                Bullet = bullet;
                MovementDirection = movementDirection;
                Angle = angle;
            }
        }

        private class LightningsBatch { 
            public List<Bullet> Bullets { get; }
            public float Angle { get; }
            public Vector3 Center { get; }

            public float Distance { get; set; }
            public float MovementSpeed { get; set; }

            public LightningsBatch(List<Bullet> bullets, Vector3 center, float angle, float speed) {
                Bullets = bullets;
                Angle = angle;
                Center = center;
                MovementSpeed = speed;
            }

            internal void Destroy() {
                foreach (var bullet in Bullets) {
                    Object.Destroy(bullet);
                }

                Bullets.Clear();
            }

            public void UpdateBullets() {
                var step = 360f / Bullets.Count;

                for (int i = 0; i < Bullets.Count; i++) {
                    var bullet = Bullets[i];

                    var rotation = Quaternion.Euler(0f, 0f, Angle + step * i);
                    var position = Center + rotation * new Vector2(0f, Distance);

                    bullet.SetRawPositionAndRotation(position, rotation);
                }
            }
        }

        private class BoxState {

        }


        private class LightningBatchState { 
            
        }

        private class State {
            public BoxState[] BoxStates { get; }
            public LightningBatchState LightningBatchStates { get; }

            public State(BoxState[] boxStates, LightningBatchState lightningBatchStates) {
                BoxStates = boxStates;
                LightningBatchStates = lightningBatchStates;
            }
        }
    }
}
