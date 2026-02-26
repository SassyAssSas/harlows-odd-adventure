using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-walls", menuName = "Project/Encounters/Attack/Cameras/Walls")]
    public class CameraWallsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private RecordSign _recordSignPrefab;

        [Header("Spawn Lines")]
        [SerializeField]
        private float _spawnLinesDistance;

        [SerializeField]
        private float _spawnLinesLength;

        [Header("Spawn Delays")]
        [SerializeField]
        private float _firstWallsSpawnDelaySeconds;

        [SerializeField]
        private float _wallsSpawnDelaySeconds;

        [SerializeField]
        private float _bulletSpawnDelaySeconds;

        [Header("Walls Properties")]
        [SerializeField, Min(3)]
        private int _bulletsPerWall;

        [SerializeField, Min(0f)]
        private float _wallStartMovementDelaySeconds;

        [SerializeField, Min(0f)]
        private float _wallMovementTimeSeconds;
        
        [SerializeField, Min(0f)]
        private float _wallMovementDistance;

        [Header("Visuals")]
        [SerializeField]
        private float _bulletSpawnAnimationTimeSeconds;

        [SerializeField]
        private float _bulletAnimationDistance;

        [SerializeField]
        private float _bulletAnimationRotation;

        private WeightsFairnessSystem fairnesSystem;

        private Stack<Wall> walls;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            walls = new();
            fairnesSystem = new(_bulletsPerWall - 2, 1f);

            var recordSign = Instantiate(_recordSignPrefab);
            recordSign.MoveToDodgeBoxCorner(DodgeBox.RoundPosition, BoxSize);
            recordSign.Flicker(cancellationToken);

            yield return Routine.WaitForAll(
                SpawnWallsRoutine(cancellationToken)
            );

            while (walls.TryPop(out Wall wall)) {
                wall.Destroy();
            }
        }

        private IEnumerator<Routine> SpawnWallsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstWallsSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                var horizontalDirection = RandomEx.Sign;
                var verticalDirection = RandomEx.Sign;

                var horizontalWall = SpawnWall(
                    DodgeBox.RoundPosition + new Vector2(_spawnLinesDistance * -horizontalDirection, _spawnLinesLength / 2f),
                    Vector2.down,
                    fairnesSystem.GetRandomIdAndRecalculateWeights() + 1,
                    new Vector2(-horizontalDirection, 1f).normalized,
                    new Vector2(horizontalDirection, 0f),
                    9
                );

                var verticalWall = SpawnWall(
                    DodgeBox.RoundPosition + new Vector2(-_spawnLinesLength / 2f, _spawnLinesDistance * -verticalDirection),
                    Vector2.right,
                    fairnesSystem.GetRandomIdAndRecalculateWeights() + 1,
                    new Vector2(-1f, -verticalDirection).normalized,
                    new Vector2(0f, verticalDirection),
                    8
                );

                walls.Push(horizontalWall);
                walls.Push(verticalWall);

                yield return Routine.WaitForAll(
                    AnimateWallSpawnRoutine(horizontalWall, cancellationToken),
                    AnimateWallSpawnRoutine(verticalWall, cancellationToken)
                );

                yield return Routine.WaitForSeconds(_wallStartMovementDelaySeconds, cancellationToken);

                yield return Routine.WaitForAll(
                    MoveWallRoutine(horizontalWall, cancellationToken),
                    MoveWallRoutine(verticalWall, cancellationToken)
                );

                yield return Routine.WaitForSeconds(_wallsSpawnDelaySeconds, cancellationToken);
            }
        }

        private Wall SpawnWall(Vector2 firstBulletPosition, Vector2 stepDirection, int skipId, Vector2 animationDirection, Vector2 movementDirection, int sortingOrder) {
            var step = stepDirection * _spawnLinesLength / (_bulletsPerWall - 1);

            var bullets = new List<Bullet>();

            for (int i = 0; i < _bulletsPerWall; i++) {
                if (i == skipId) {
                    continue;
                }

                var position = firstBulletPosition + step * i;

                var bullet = Instantiate(_bulletPrefab, position, new());
                bullet.Alpha = 0f;
                bullet.SortingOrder = sortingOrder;

                bullets.Add(bullet);
            }

            return new Wall(bullets, firstBulletPosition, animationDirection, movementDirection, stepDirection, skipId);
        }

        private IEnumerator<Routine> AnimateWallSpawnRoutine(Wall wall, CancellationToken cancellationToken) {
            for (int i = 0; i < wall.Bullets.Count; i++) {
                var bullet = wall.Bullets[i];

                Routine.Run(AnimateBulletSpawnRoutine(bullet, wall.AnimationDirection, cancellationToken));

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> AnimateBulletSpawnRoutine(Bullet bullet, Vector2 direction, CancellationToken cancellationToken) {
            var startPosition = bullet.RawPosition + direction * _bulletAnimationDistance;
            var targetPosition = bullet.RawPosition;

            var startRotation = direction.x * _bulletAnimationRotation;

            yield return Routine.DoOverTime(_bulletSpawnAnimationTimeSeconds, cancellationToken, (t) => {
                bullet.Alpha = t;

                var position = Vector2.Lerp(startPosition, targetPosition, Easing.OutSine(t));
                var rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startRotation, 0f, t));

                bullet.SetRawPositionAndRotation(position, rotation);
            });
        }

        private IEnumerator<Routine> MoveWallRoutine(Wall wall, CancellationToken cancellationToken) {
            var startPosition = wall.Position;
            var targetPosition = startPosition + wall.MovementDirection * _wallMovementDistance;

            var step = wall.StepDirection * _spawnLinesLength / (_bulletsPerWall - 1);

            yield return Routine.DoOverTime(_wallMovementTimeSeconds, cancellationToken, (t) => {
                wall.Position = Vector2.LerpUnclamped(startPosition, targetPosition, Easing.InBack(t));

                var distance = Vector2.Distance(wall.Position, targetPosition);

                for (int i = 0; i < wall.Bullets.Count; i++) {
                    var bullet = wall.Bullets[i];

                    bullet.RawPosition = i >= wall.HoleId
                        ? wall.Position + step * (i + 1)
                        : wall.Position + step * i;

                    bullet.Alpha = distance * 2f;
                }                
            });
        }

        private class Wall {
            public List<Bullet> Bullets { get; set; }

            public Vector2 Position { get; set; }

            public Vector2 MovementDirection { get; }
            public Vector2 AnimationDirection { get; }
            public Vector2 StepDirection { get; }
            public int HoleId { get; }

            public Wall(List<Bullet> bullets, Vector2 position, Vector2 animationDirection, Vector2 movementDirection, Vector2 stepDirection, int holeId) {
                Bullets = bullets;
                AnimationDirection = animationDirection;
                Position = position;
                MovementDirection = movementDirection;
                StepDirection = stepDirection;
                HoleId = holeId;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    Object.Destroy(bullet.gameObject);
                }

                Bullets.Clear();
            }
        }

        private enum Orientation {
            Horizontal = 0,
            Vertical = 1
        }
    }
}
