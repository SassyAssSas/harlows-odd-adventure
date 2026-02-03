using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "splitting-snakes", menuName = "Project/Attacks/Cone/Splitting Snakes")]
    public class SplittingSnakesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Snake Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstSnakeSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _snakeSpawnDelaySeconds;

        [Header("Snakes Properties")]
        [SerializeField, Min(1)]
        private int _bulletsPerSnake;

        [SerializeField, Min(0f)]
        private float _bulletsHorizontalDistance;

        [SerializeField, Min(0f)]
        private float _sineDensity = 1f;

        [SerializeField, Min(0f)]
        private float _sineHeight = 1f;

        [Header("Snake Splitting")]
        [SerializeField]
        private float _bulletRotationTimeSeconds;

        [SerializeField]
        private float _bulletRotationEasingIntensity;

        [Header("Bullets")]
        [SerializeField]
        private float _bulletMovementDelaySeconds;

        [SerializeField]
        private float _bulletInitialMovementSpeed;

        [SerializeField]
        private float _bulletMaxMovementSpeed;

        [SerializeField]
        private float _bulletMovementAcceleration;

        [Header("Debug")]
        [SerializeField]
        private bool _drawGizmos;

        [SerializeField]
        private float _gizmosHorizontalDistance;

        private List<Snake> snakes;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            snakes = new();

            yield return Routine.WaitForAll(
                SpawnSnakesRoutine(cancellationToken)

            );

            foreach (var snake in snakes) {
                snake.Destroy();
            }

            snakes.Clear();
        }

        private IEnumerator<Routine> SpawnSnakesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSnakeSpawnDelaySeconds);

            var sign = RandomEx.Sign;

            while (!cancellationToken.IsCancellationRequested) {
                var bullets = new List<Bullet>();

                var basePosition = DodgeBox.RawPosition + new Vector2(sign * 1.5f, 0f);
                var offset = Random.Range(0f, 2f / _sineDensity);

                for (int i = 0; i < _bulletsPerSnake; i++) {
                    var positionX = basePosition.x + sign * _bulletsHorizontalDistance * i;
                    var positionY = GetSinePosition(positionX + offset);

                    var position = basePosition + new Vector2(positionX, positionY);

                    var offsetPositionX = positionX - sign * 0.01f;
                    var offsetPositionY = GetSinePosition(offsetPositionX + offset);

                    var lookDirection = basePosition + new Vector2(offsetPositionX, offsetPositionY) - position;

                    var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, 90f * sign));
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                    bullet.transform.up = lookDirection;

                    bullets.Add(bullet);
                }

                var snake = new Snake(bullets, basePosition, sign, offset);

                Routine.Run(HandleSnakeRoutine(snake, cancellationToken));

                sign = -sign;

                yield return Routine.WaitForSeconds(_snakeSpawnDelaySeconds);
            }
        }

        private IEnumerator<Routine> HandleSnakeRoutine(Snake snake, CancellationToken cancellationToken) {
            

            yield return Routine.WaitForSeconds(1f, cancellationToken);

            var direction = RandomEx.Sign;
            var awaiters = new List<RoutineAwaiter>();

            foreach (var bullet in snake.Bullets) {
                awaiters.Add(Routine.Run(RotateBulletRoutine(bullet, direction, cancellationToken)));

                direction = -direction;
            }

            yield return Routine.WaitForAll(awaiters);

            yield return Routine.WaitForSeconds(_bulletMovementDelaySeconds, cancellationToken);

            var speed = _bulletInitialMovementSpeed;

            while (!cancellationToken.IsCancellationRequested) {
                speed += Time.deltaTime * _bulletMovementAcceleration;
                if (speed > _bulletMaxMovementSpeed) {
                    speed = _bulletMaxMovementSpeed;
                }

                foreach (var bullet in snake.Bullets) {
                    bullet.RawPosition3D += Time.deltaTime * speed * bullet.transform.up;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> RotateBulletRoutine(Bullet bullet, float direction, CancellationToken cancellationToken) {
            var startRotation = bullet.transform.eulerAngles.z;
            var targetRotation = startRotation + direction * 90;

            yield return Routine.DoOverTime(_bulletRotationTimeSeconds, cancellationToken, (t) => {
                var rotation = Mathf.LerpUnclamped(startRotation, targetRotation, Easing.OutBack(t, _bulletRotationEasingIntensity));

                bullet.transform.eulerAngles = bullet.transform.eulerAngles.But(z: rotation);
            });
        }

        private float GetSinePosition(float t) {
            return Mathf.Sin(t * Mathf.PI * _sineDensity) * _sineHeight;
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (!_drawGizmos) {
                return;
            }

            var sign = 1f;
            var basePosition = dodgeBox.transform.position + new Vector3(sign * _gizmosHorizontalDistance, 0f);

            for (int i = 0; i < _bulletsPerSnake; i++) {
                var positionX = basePosition.x + sign * _bulletsHorizontalDistance * i;
                var positionY = GetSinePosition(positionX);

                var position = basePosition + new Vector3(positionX, positionY);

                var offsetPositionX = positionX - sign * 0.01f;
                var offsetPositionY = GetSinePosition(offsetPositionX);

                var offsetPosition = basePosition + new Vector3(offsetPositionX, offsetPositionY);

                Gizmos.color = Color.green;
                Gizmos.DrawCube(position, new Vector3(0.25f, 0.25f));

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(position, position + (offsetPosition - position).normalized);
            }
        }

        private class Snake {
            public List<Bullet> Bullets { get; }

            public Vector2 Position { get; set; }
            public float Direction { get; set; }
            public float Offset { get; set; }

            public Snake(List<Bullet> bullets, Vector2 position, float direction, float offset) {
                Bullets = bullets;
                Position = position;
                Direction = direction;
                Offset = offset;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    Object.Destroy(bullet.gameObject);
                }
            }
        }
    }
}
