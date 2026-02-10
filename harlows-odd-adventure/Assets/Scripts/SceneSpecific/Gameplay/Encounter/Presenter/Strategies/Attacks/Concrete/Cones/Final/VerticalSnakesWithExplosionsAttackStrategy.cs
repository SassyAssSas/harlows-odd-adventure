using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "final-vertical-snakes-with-explosions", menuName = "Project/Encounters/Attack/Traffic Cones/FINAL/Vertical Snakes with Explosions", order = 5)]
    public class VerticalSnakesWithExplosionsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private BulletBox _boxPrefab;

        [Header("Box Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _boxSpawnAreaHorizontalDistance;

        [SerializeField, Min(0f)]
        private float _boxSpawnAreaVerticalDistance;

        [SerializeField]
        private Vector2 _boxSpawnAreaSize;

        [Header("Box Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _minBoxSpawnDelay;

        [SerializeField, Min(0.001f)]
        private float _maxBoxSpawnDelay;

        [Header("Box Properties")]
        [SerializeField, Min(0f)]
        private int _boxMovementSpeed;

        [SerializeField, Min(0f)]
        private int _bulletsPerBox;

        [SerializeField, Min(0f)]
        private int _boxBulletMovementSpeed;

        [Header("Snakes Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _snakesSpawnAreaVerticalDistance;

        [SerializeField]
        private Vector2 _snakesSpawnAreaSize;

        [SerializeField, Min(0f)]
        private float _snakesDespawnLineVerticalDistance;

        [Header("Snake Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstSnakeSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _snakeSpawnDelaySeconds;

        [Header("Snakes Properties")]
        [SerializeField, Min(1)]
        private int _minBulletsPerSnake;

        [SerializeField, Min(1)]
        private int _maxBulletsPerSnake;

        [SerializeField, Min(0f)]
        private float _bulletsDistance;

        [SerializeField, Min(0f)]
        private float _minSineDensity = 1f;

        [SerializeField, Min(0f)]
        private float _maxSineDensity = 1f;

        [SerializeField, Min(0f)]
        private float _minSineHeight = 1f;

        [SerializeField, Min(0f)]
        private float _maxSineHeight = 1f;

        [SerializeField, Min(0f)]
        private float _snakeMinMovementSpeed;

        [SerializeField, Min(0f)]
        private float _snakeMaxMovementSpeed;

        [Header("Visuals")]
        [SerializeField]
        private float _snakeBulletFadeInTimeSeconds;

        [SerializeField]
        private float _snakeNextBulletFadeInDelaySeconds;

        [Header("Fairness")]
        [SerializeField]
        private TimedFairnessLines _fairnessColumns;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSnakeSpawnAreaGizmos = true;

        [SerializeField]
        private bool _drawSnakeColumnsGizmos = true;

        [SerializeField]
        private bool _drawColumnBlockedMarkersGizmos = true;

        [SerializeField]
        private bool _drawBoxSpawnAreaGizmos = true;

        private List<Snake> snakes;
        private double _columnBlockTimes;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            _fairnessColumns.Initialize();

            snakes = new();

            yield return Routine.WaitForAll(
                SpawnBoxesRoutine(cancellationToken),
                SpawnSnakesRoutine(cancellationToken),
                HandleSnakesMovement(cancellationToken)
            );

            foreach (var snake in snakes) {
                snake.Destroy();
            }

            snakes.Clear();
        }

        private IEnumerator<Routine> SpawnBoxesRoutine(CancellationToken cancellationToken) {
            var sign = RandomEx.Sign;

            while (!cancellationToken.IsCancellationRequested) {
                var position = RandomEx.GetPositionWithinBounds(DodgeBox.RawPosition + new Vector2(sign * _boxSpawnAreaHorizontalDistance, 0f), _boxSpawnAreaSize);

                Routine.Run(SpawnBoxRoutine(position, cancellationToken));

                sign = -sign;    

                yield return Routine.WaitForSeconds(Random.Range(_minBoxSpawnDelay, _maxBoxSpawnDelay), cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnBoxRoutine(Vector2 position, CancellationToken cancellationToken) {
            var box = Instantiate(_boxPrefab, position.But(y: position.y + 12f), new());
            box.Initialize(AudioPlayer);

            yield return Routine.WaitForSubroutine(MoveAndExplodeBoxRoutine(box, position.y, cancellationToken));

            var bullets = new List<Bullet>(_bulletsPerBox);

            var angleStep = 360f / _bulletsPerBox;

            for (int i = 0; i < _bulletsPerBox; i++) {
                var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, angleStep * i));
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                bullets.Add(bullet);
            }

            var elapsedTime = 0f;
            var cameraBounds = Camera.main.GetBounds(Vector2.one);

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += _boxBulletMovementSpeed * Time.deltaTime * bullet.transform.up;

                    if (!cameraBounds.Contains(bullet.RawPosition)) {
                        Destroy(bullet.gameObject);
                        bullets.RemoveAt(i);
                    }
                }

                yield return Routine.NextFrame();
            }

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }
        }

        private IEnumerator<Routine> MoveAndExplodeBoxRoutine(BulletBox box, float targetY, CancellationToken cancellationToken) {
            Routine.Run(box.FlickerRoutine(cancellationToken));

            var direction = Mathf.Sign(targetY - box.RawPosition.y);

            while (!Mathf.Approximately(box.RoundPosition.y, targetY) && !cancellationToken.IsCancellationRequested) {
                var deltaY = _boxMovementSpeed * direction * Time.deltaTime;

                if (box.RawPosition.y < targetY == box.RawPosition.y + deltaY < targetY) {
                    box.RawPosition = box.RawPosition.But(y: box.RawPosition.y + deltaY);
                }
                else {
                    box.RawPosition = box.RawPosition.But(y: targetY);
                    break;
                }

                yield return Routine.NextFrame();
            }

            if (!cancellationToken.IsCancellationRequested) {
                Routine.Run(box.ExplodeAndDestroySelfRoutine(cancellationToken));
            }
            else {
                Destroy(box.gameObject);
            }
        }

        private IEnumerator<Routine> SpawnSnakesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSnakeSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                var columnId = _fairnessColumns.SelectRandomIndexAndBlockLines();

                if (columnId == -1) {
                    yield return Routine.WaitForFixedUpdate();
                    Debug.Log("No avaliable columns.");

                    continue;
                }

                var headPosition = GetRandomSnakeSpawnPositionOnColumn(columnId);

                var bulletsAmount = Random.Range(_minBulletsPerSnake, _maxBulletsPerSnake);
                var sineDensity = Random.Range(_minSineDensity, _maxSineDensity);
                var sineHeight = Random.Range(_minSineHeight, _maxSineHeight);
                var sineOffset = Random.Range(0f, 2f / sineDensity);
                var movementSpeed = Random.Range(_snakeMinMovementSpeed, _snakeMaxMovementSpeed);

                var bullets = new List<Bullet>();

                for (int i = 0; i < bulletsAmount; i++) {
                    var positionY = headPosition.y + _bulletsDistance * i;
                    var positionX = headPosition.x + GetSinePosition(positionY + sineOffset, sineDensity, sineHeight);

                    var position = new Vector2(positionX, positionY);

                    var offsetY = position.y - 0.01f;
                    var offsetX = headPosition.x + GetSinePosition(offsetY + sineOffset, sineDensity, sineHeight);

                    var lookDirection = new Vector2(offsetX, offsetY) - position;

                    var bullet = Instantiate(_bulletPrefab, position, new());
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                    bullet.transform.up = lookDirection;

                    bullets.Add(bullet);
                }

                var snake = new Snake(bullets, headPosition, movementSpeed, sineOffset, sineDensity, sineHeight);

                Routine.Run(SnakeFadeInRoutine(snake, cancellationToken));

                snakes.Add(snake);

                yield return Routine.WaitForSeconds(_snakeSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleSnakesMovement(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = snakes.Count - 1; i >= 0; i--) {
                    var snake = snakes[i];

                    snake.HeadPosition += Time.deltaTime * snake.MovementSpeed * Vector2.down;

                    for (int j = snake.Bullets.Count - 1; j >= 0; j--) {
                        var bullet = snake.Bullets[j];

                        var y = snake.HeadPosition.y + _bulletsDistance * j;
                        var x = snake.HeadPosition.x + GetSinePosition(y + snake.Offset, snake.SineDensity, snake.SineHeight);

                        var position = new Vector2(x, y);
                        var lookDirection = position - bullet.RawPosition;

                        bullet.RawPosition = position;
                        bullet.transform.up = lookDirection;

                        if (bullet.RawPosition.y < DodgeBox.RawPosition.y - _snakesDespawnLineVerticalDistance) {
                            snake.Bullets.RemoveAt(j);
                            Destroy(bullet.gameObject);

                            snake.HeadPosition += new Vector2(0f, _bulletsDistance);
                        }
                    }

                    if (snake.Bullets.Count == 0) {
                        snakes.RemoveAt(i);
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SnakeFadeInRoutine(Snake snake, CancellationToken cancellationToken) {
            foreach (var bullet in snake.Bullets) {
                bullet.Alpha = 0f;
            }

            foreach (var bullet in snake.Bullets) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                Routine.Run(bullet.FadeInRoutine(_snakeBulletFadeInTimeSeconds, cancellationToken));

                yield return Routine.WaitForSeconds(_snakeNextBulletFadeInDelaySeconds, cancellationToken);
            }
        }

        private float GetSinePosition(float t, float sineDensity, float sineHeight) {
            return Mathf.Sin(t * Mathf.PI * sineDensity) * sineHeight;
        }

        private Vector2 GetRandomSnakeSpawnPositionOnColumn(int rowId) {
            var rowWidth = _snakesSpawnAreaSize.x / _fairnessColumns.LinesAmount;

            var headPositionX = Random.Range(
                    DodgeBox.RawPosition.x - _snakesSpawnAreaSize.x / 2f + rowId * rowWidth,
                    DodgeBox.RawPosition.x - _snakesSpawnAreaSize.x / 2f + (rowId + 1) * rowWidth
                );

            var headPositionY = Random.Range(
                DodgeBox.RawPosition.y + _snakesSpawnAreaVerticalDistance - _snakesSpawnAreaSize.y / 2f,
                DodgeBox.RawPosition.y + _snakesSpawnAreaVerticalDistance + _snakesSpawnAreaSize.y / 2f
            );

            return new Vector2(headPositionX, headPositionY);
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (_drawSnakeColumnsGizmos) {
                Gizmos.color = new Color(1f, 1f, 0f, 0.4f);
                var startPosition = dodgeBox.transform.position + new Vector3(-_snakesSpawnAreaSize.x / 2f, _snakesSpawnAreaVerticalDistance - _snakesSpawnAreaSize.y / 2f);
                var step = new Vector3(_snakesSpawnAreaSize.x / _fairnessColumns.LinesAmount, 0f);

                for (int i = 0; i < _fairnessColumns.LinesAmount + 1; i++) {
                    var fromPosition = startPosition + step * i;
                    var toPosition = fromPosition.But(y: dodgeBox.transform.position.y - BoxSize.y / 2f);

                    Gizmos.DrawLine(fromPosition, toPosition);
                }
            }

            if (_drawSnakeSpawnAreaGizmos) {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(0f, _snakesSpawnAreaVerticalDistance), _snakesSpawnAreaSize);

                Gizmos.color = Color.red;
                Gizmos.DrawLine(
                    dodgeBox.transform.position + new Vector3(-_snakesSpawnAreaSize.x / 2f, -_snakesDespawnLineVerticalDistance),
                    dodgeBox.transform.position + new Vector3(_snakesSpawnAreaSize.x / 2f, -_snakesDespawnLineVerticalDistance)
                );
            }

            if (_drawColumnBlockedMarkersGizmos) {
                Gizmos.color = new Color(1f, 0f, 0f, 0.4f);

                var step = new Vector3(_snakesSpawnAreaSize.x / _fairnessColumns.LinesAmount, 0f);
                var startPosition = dodgeBox.transform.position + new Vector3((-_snakesSpawnAreaSize.x + step.x) / 2f, _snakesSpawnAreaVerticalDistance - _snakesSpawnAreaSize.y / 2f - 0.125f);
                var size = new Vector3(step.x * 0.95f, 0.25f);

                for (int i = 0; i < _fairnessColumns.BlockTimes?.Count; i++) {
                    if (_fairnessColumns.BlockTimes?[i] > Time.timeAsDouble) {
                        var center = startPosition + step * i;

                        Gizmos.DrawCube(center, size);
                    }
                }
            }

            if (_drawBoxSpawnAreaGizmos) {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_boxSpawnAreaHorizontalDistance, _boxSpawnAreaVerticalDistance), _boxSpawnAreaSize);
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_boxSpawnAreaHorizontalDistance, _boxSpawnAreaVerticalDistance), _boxSpawnAreaSize);
            }
        }

        private class Snake {
            public List<Bullet> Bullets { get; }

            public Vector2 HeadPosition { get; set; }
            public float MovementSpeed { get; set; }
            public float Offset { get; set; }

            public float SineDensity { get; set; }
            public float SineHeight { get; set; }

            public Snake(List<Bullet> bullets, Vector2 headPosition, float movementSpeed, float offset, float sineDensity, float sineHeight) {
                Bullets = bullets;
                HeadPosition = headPosition;
                Offset = offset;
                SineDensity = sineDensity;
                SineHeight = sineHeight;
                MovementSpeed = movementSpeed;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    Object.Destroy(bullet.gameObject);
                }
            }
        }
    }
}
