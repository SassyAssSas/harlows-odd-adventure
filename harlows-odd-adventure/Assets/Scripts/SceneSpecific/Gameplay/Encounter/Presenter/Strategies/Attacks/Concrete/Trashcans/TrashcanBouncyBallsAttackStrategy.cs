using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-bouncy-balls", menuName = "Project/Encounters/Attack/Trashcans/Bouncy Balls")]
    public class TrashcanBouncyBallsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawning")]
        [SerializeField, Min(0f)]
        private float _spawnAreaVerticalDistance;

        [SerializeField, Min(0f)]
        private Vector2 _spawnAreaSize;

        [SerializeField, Min(0)]
        private int _ballsAmount;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _spawnDelaySeconds;

        [Header("Balls Properties")]
        [SerializeField, Min(0f)]
        private float _ballMinScale;

        [SerializeField, Min(0f)]
        private float _ballMaxScale;

        [Header("Balls Horizontal Velocity")]
        [SerializeField, Min(0f)]
        private float _ballMinHorizontalVelocity;

        [SerializeField, Min(0f)]
        private float _ballMaxHorizontalVelocity;

        [Header("Balls Fall Speed")]
        [SerializeField, Min(0f)]
        private float _ballInitialFallSpeed;

        [SerializeField, Min(0f)]
        private float _ballMaxFallSpeed;

        [SerializeField, Min(0f)]
        private float _ballFallSpeedAcceleration;

        [Header("Balls Rotation")]
        [SerializeField, Min(0f)]
        private float _ballsRotationSpeed;

        [Header("Walls")]
        [SerializeField, Min(0f)]
        private float _wallsHorizontalMargin;

        [SerializeField, Min(0f)]
        private float _floorVerticalMargin;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBullet = 1;

        [SerializeField, Min(1)]
        private int _columnsAmount;

        [SerializeField, Min(0f)]
        private float _weightCost;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _ballFadeInTimeSeconds;

        private List<Ball> balls;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            balls = new();

            yield return Routine.WaitForAll(
                SpawnBallsRoutine(cancellationToken),
                HandleBallsRoutine(cancellationToken)
            );

            foreach (var ball in balls) {
                Destroy(ball.Bullet.gameObject);
            }

            balls.Clear();
        }

        private IEnumerator<Routine> SpawnBallsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSpawnDelaySeconds, cancellationToken);

            var sizesIds = RandomEx.ShuffledIds(1, _ballsAmount);

            var spawnAreaFairness = new WeightsFairnessSystem(_columnsAmount, _weightCost);
            var horizontalVelocityFairness = new WeightsFairnessSystem(2, 0.25f);

            for (int i = 0; i < _ballsAmount && !cancellationToken.IsCancellationRequested; i++) {
                var id = spawnAreaFairness.GetRandomIdAndRecalculateWeights();

                var position = RandomEx.GetPositionWithinBoundsColumns(DodgeBox.RawPosition + new Vector2(0f, _spawnAreaVerticalDistance), _spawnAreaSize, _columnsAmount, id);
                var rotation = RandomEx.Rotation2D;

                var bullet = Instantiate(_bulletPrefab, position, rotation);
                bullet.SetLocalScale(Mathf.Lerp(_ballMaxScale, _ballMinScale, (float)sizesIds[i] / _ballsAmount));
                bullet.TensionPoints = _tensionPointsPerBullet;

                Routine.Run(bullet.FadeInRoutine(_ballFadeInTimeSeconds, cancellationToken));

                var horizontalVelocitySign = horizontalVelocityFairness.GetRandomIdAndRecalculateWeights() == 0 ? 1f : -1f;
                var horizontalVelocity = Random.Range(_ballMinHorizontalVelocity, _ballMaxHorizontalVelocity) * horizontalVelocitySign;

                var ball = new Ball(bullet, new Vector2(horizontalVelocity, _ballInitialFallSpeed));

                balls.Add(ball);

                yield return Routine.WaitForSeconds(_spawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBallsRoutine(CancellationToken cancellationToken) {
            var minX = DodgeBox.RawPosition.x - BoxSize.x / 2f + _wallsHorizontalMargin;
            var maxX = DodgeBox.RawPosition.x + BoxSize.x / 2f - _wallsHorizontalMargin;
            var minY = DodgeBox.RawPosition.y - BoxSize.y / 2f + _floorVerticalMargin;

            while (!cancellationToken.IsCancellationRequested) {
                foreach (var ball in balls) {
                    ball.Velocity -= Time.deltaTime * new Vector2(0f, _ballFallSpeedAcceleration);
                    if (ball.Velocity.y < -_ballMaxFallSpeed) {
                        ball.Velocity = ball.Velocity.But(y: -_ballMaxFallSpeed);
                    }

                    if (ball.PreviousFrameVelocity.y > 0 && ball.Velocity.y <= 0) {
                        ball.Bullet.ResetTensionPoints();
                    }

                    var position = ball.Bullet.RawPosition + Time.deltaTime * ball.Velocity;

                    if (position.y < minY) {
                        position.y = minY;
                        ball.Velocity = ball.Velocity.But(y: -ball.Velocity.y);
                    }

                    if (ball.Bullet.RawPosition.x < minX) {
                        position.x = minX;
                        ball.Velocity = ball.Velocity.But(x: -ball.Velocity.x);
                    }
                    else if (ball.Bullet.RawPosition.x > maxX) {
                        position.x = maxX;
                        ball.Velocity = ball.Velocity.But(x: -ball.Velocity.x);
                    }

                    var rotation = ball.Bullet.transform.eulerAngles.z + Time.deltaTime * _ballsRotationSpeed * -ball.Velocity.x;

                    ball.Bullet.SetRawPositionAndRotation(position, rotation);

                    ball.PreviousFrameVelocity = ball.Velocity;
                }

                yield return Routine.NextFrame();
            }
        }

        private class Ball {
            public Bullet Bullet { get; }

            public Vector2 Velocity { get; set; }
            public Vector2 PreviousFrameVelocity { get; set; }

            public Ball(Bullet bullet, Vector2 velocity) {
                Bullet = bullet;
                Velocity = velocity;
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(0f, _spawnAreaVerticalDistance), _spawnAreaSize);

            var minX = dodgeBox.transform.position.x - BoxSize.x / 2f + _wallsHorizontalMargin;
            var maxX = dodgeBox.transform.position.x + BoxSize.x / 2f - _wallsHorizontalMargin;
            var minY = dodgeBox.transform.position.y - BoxSize.y / 2f + _floorVerticalMargin;
            var maxY = dodgeBox.transform.position.y + BoxSize.y / 2f;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(new Vector3(minX, maxY), new Vector3(minX, minY));
            Gizmos.DrawLine(new Vector3(minX, minY), new Vector3(maxX, minY));
            Gizmos.DrawLine(new Vector3(maxX, minY), new Vector3(maxX, maxY));
        }
    }
}
