using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-shooting-circle", menuName = "Project/Encounters/Attack/Gaster/Shooting Circle")]
    public class GasterShootingCircleAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _boxBulletPrefab;

        [Header("Spawning")]
        [SerializeField, Min(0f)]
        private float _spawnPointVerticalDistance;

        [SerializeField, Min(0f)]
        private float _spawnRadius;

        [SerializeField, Min(0f)]
        private float _spawnMinAngleDistance;

        [SerializeField, Min(0f)]
        private float _spawnMaxAngleDistance;

        [SerializeField, Min(0f)]
        private float _sprayAngle;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstSnakeSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _snakeSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _boxSpawnDelaySeconds;

        [Header("Box Properties")]
        [SerializeField, Min(0f)]
        private float _boxMaxSize;

        [SerializeField, Min(0f)]
        private float _boxMinSize;

        [Header("Box Movement")]
        [SerializeField, Min(0f)]
        private float _boxInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _boxMaxMovementSpeed;

        [SerializeField, Min(0f)]
        private float _boxMovementSpeedAcceleration;

        [Header("Box Rotation")]
        [SerializeField, Min(0f)]
        private float _boxRotationSpeed;

        [Header("Snakes Properties")]
        [SerializeField, Min(2)]
        private int _boxesPerSnake;

        [SerializeField, Min(2)]
        private float _boxesRotationAngleOffset;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        private List<Box> boxes;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            boxes = new();
            
            yield return Routine.WaitForAll(
                SpawnBoxesRoutine(cancellationToken),
                HandleBoxesRoutine(cancellationToken)
            );

            foreach (var box in boxes) {
                Destroy(box.Bullet.gameObject);
            }

            boxes.Clear();
        }

        private IEnumerator<Routine> SpawnBoxesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSnakeSpawnDelaySeconds, cancellationToken);

            var count = 0;
            var angleOffset = Random.Range(0f, _sprayAngle);

            while (!cancellationToken.IsCancellationRequested) {
                var angle = 180f + Mathf.PingPong(count * Random.Range(_spawnMinAngleDistance, _spawnMaxAngleDistance) + angleOffset, _sprayAngle) - _sprayAngle / 2f;
                var offset = Quaternion.Euler(0f, 0f, angle) * new Vector3(0f, _spawnRadius);
                var position = DodgeBox.RawPosition3D + new Vector3(0f, _spawnPointVerticalDistance) + offset;

                Routine.Run(SpawnSnakeRoutine(position, RandomEx.Angle, offset.normalized, cancellationToken));

                count++;

                yield return Routine.WaitForSeconds(_snakeSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnSnakeRoutine(Vector2 position, float angle, Vector2 movementDirection, CancellationToken cancellationToken) {
            for (int i = 0; i < _boxesPerSnake; i++) {
                var bullet = Instantiate(_boxBulletPrefab, position, Quaternion.Euler(0f, 0f, angle * (i + 1)));
                bullet.SetLocalScale(Mathf.Lerp(_boxMaxSize, _boxMinSize, (i + 1f) / _boxesPerSnake));

                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                var perpendicularDirection = Quaternion.Euler(0f, 0f, 90f) * movementDirection;

                var box = new Box(bullet, position, movementDirection, _boxInitialMovementSpeed, perpendicularDirection, RandomEx.Sign);

                boxes.Add(box);

                yield return Routine.WaitForSeconds(_boxSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBoxesRoutine(CancellationToken cancellationToken) {
            var minY = Camera.main.GetBounds(Vector2.one).min.y;

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = boxes.Count - 1; i >= 0; i--) {
                    var box = boxes[i];

                    box.MovementSpeed += Time.deltaTime * _boxMovementSpeedAcceleration;
                    if (box.MovementSpeed > _boxMaxMovementSpeed) {
                        box.MovementSpeed = _boxMaxMovementSpeed;
                    }

                    box.Position += Time.deltaTime * box.MovementSpeed * box.MovementDirection;

                    if (box.Position.y < minY) {
                        boxes.RemoveAt(i);
                        Destroy(box.Bullet.gameObject);
                    }

                    var position = box.Position + Mathf.Sin(Time.time * Mathf.PI) * 0.1f * box.PerpendicularDirection; // TEMP TIME
                    var rotation = box.Bullet.transform.eulerAngles.z + Time.deltaTime * _boxRotationSpeed;

                    box.Bullet.SetRawPositionAndRotation(position, rotation);
                }
                
                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            var center = dodgeBox.transform.position + new Vector3(0f, _spawnPointVerticalDistance);

            GizmosEx.DrawMarker(center);
            GizmosEx.DrawWireCircle(center, _spawnRadius, 36);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(center, center + Quaternion.Euler(0f, 0f, _sprayAngle / 2f) * new Vector2(0, -8f));
            Gizmos.DrawLine(center, center + Quaternion.Euler(0f, 0f, -_sprayAngle / 2f) * new Vector2(0, -8f));
        }
        
        private class Box {
            public Bullet Bullet { get; }
            
            public Vector2 Position { get; set; }
            public Vector2 MovementDirection { get; set; }
            public float MovementSpeed { get; set; }
            public Vector2 PerpendicularDirection { get; set; }
            public float RotationDirection { get; set; }

            public Box(Bullet bullet, Vector2 position, Vector2 movementDirection, float movementSpeed, Vector2 perpendicularDirection, float rotationDirection) {
                Bullet = bullet;
                Position = position;
                MovementDirection = movementDirection;
                MovementSpeed = movementSpeed;
                PerpendicularDirection = perpendicularDirection;
                RotationDirection = rotationDirection;
            }
        }
    }
}
