using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "omega-splitting-snakes", menuName = "Project/Encounters/Attack/Traffic Cones/OMEGA/Splitting Snakes", order = 4)]
    public class SplittingSnakesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private LineRenderer _linePrefab;

        [Header("Snake Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _snakesSpawnAreasHorisontalDistance;

        [SerializeField]
        private Vector2 _snakesSpawnAreaSize;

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
        private float _bulletsHorizontalDistance;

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

        [Header("Snake Splitting")]
        [SerializeField]
        private float _bulletRotationTimeSeconds;

        [SerializeField]
        private float _bulletRotationEasingIntensity;

        [Tooltip("When set to 0 snake will split when it's middle position equals DodgeBox position X")]
        [SerializeField]
        private float _bulletSplitMaxHorizontalOffset;

        [Header("Bullets")]
        [SerializeField]
        private float _bulletMovementDelaySeconds;

        [SerializeField]
        private float _bulletInitialMovementSpeed;

        [SerializeField]
        private float _bulletMaxMovementSpeed;

        [SerializeField]
        private float _bulletMovementAcceleration;

        [SerializeField]
        private float _bulletMinY;

        [SerializeField]
        private float _bulletMaxY;

        [Header("Visuals")]
        [SerializeField]
        private float _snakeBulletFadeInTimeSeconds;

        [SerializeField]
        private float _snakeNextBulletFadeInDelaySeconds;

        [Header("Warnings")]
        [SerializeField]
        private float _warningLinesFadeInTimeSeconds;

        [SerializeField]
        private float _warningLinesFadeOutTimeSeconds;

        [SerializeField]
        private Color _warningLinesColor;

        [SerializeField, Min(0f)]
        private float _warningLinesWidth;

        [SerializeField, Min(0f)]
        private float _warningLinesLength;

        [Header("Fairness")]
        [SerializeField]
        private int _rowsAmount;

        [SerializeField, Min(0f)]
        private float _spawnCost;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSnakeGizmos;

        [SerializeField]
        private bool _drawSpawnAreasGizmos;

        [SerializeField]
        private bool _drawDespawnLinesGizmos;

        [SerializeField]
        private bool _drawRows;

        private float[] rowsWeights;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            rowsWeights = new float[_rowsAmount];
            System.Array.Fill(rowsWeights, 1f / _rowsAmount);

            yield return Routine.WaitForAll(
                SpawnSnakesRoutine(cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnSnakesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSnakeSpawnDelaySeconds);

            var movementDirection = RandomEx.Sign;

            while (!cancellationToken.IsCancellationRequested) {
                var bullets = new List<Bullet>();

                var rowId = SelectRowId();

                RecalculateRowWeights(rowId);

                var bulletsAmount = Random.Range(_minBulletsPerSnake, _maxBulletsPerSnake + 1);

                var spawnX = Random.Range(
                    DodgeBox.RawPosition.x - movementDirection * _snakesSpawnAreasHorisontalDistance - movementDirection * _snakesSpawnAreaSize.x / 2f,
                    DodgeBox.RawPosition.x - movementDirection * _snakesSpawnAreasHorisontalDistance + movementDirection * _snakesSpawnAreaSize.x / 2f
                );

                var spawnY = GetRandomHeightOnRow(rowId);
                var basePosition = new Vector2(spawnX, spawnY);

                var sineDensity = Random.Range(_minSineDensity, _maxSineDensity);
                var sineHeight = Random.Range(_minSineHeight, _maxSineHeight);

                var offset = Random.Range(0f, 2f / sineDensity);

                for (int i = 0; i < bulletsAmount; i++) {
                    var positionX = basePosition.x - movementDirection * _bulletsHorizontalDistance * i;
                    var positionY = GetSinePosition(positionX + offset, sineDensity, sineHeight);

                    var position = basePosition + new Vector2(positionX, positionY);

                    var offsetPositionX = positionX + movementDirection * 0.01f;
                    var offsetPositionY = GetSinePosition(offsetPositionX + offset, sineDensity, sineHeight);

                    var lookDirection = basePosition + new Vector2(offsetPositionX, offsetPositionY) - position;

                    var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, 90f * -movementDirection));
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                    bullet.transform.up = lookDirection;

                    bullets.Add(bullet);
                }

                var movementSpeed = Random.Range(_snakeMinMovementSpeed, _snakeMaxMovementSpeed);

                var snake = new Snake(bullets, basePosition, movementDirection, movementSpeed, offset, sineDensity, sineHeight);

                Routine.Run(HandleSnakeRoutine(snake, cancellationToken));

                movementDirection = -movementDirection;

                yield return Routine.WaitForSeconds(_snakeSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleSnakeRoutine(Snake snake, CancellationToken cancellationToken) {
            Routine.Run(SnakeFadeInRoutine(snake, cancellationToken));

            var offset = Random.Range(-_bulletSplitMaxHorizontalOffset, _bulletSplitMaxHorizontalOffset);
            var snakeMaxX = DodgeBox.RawPosition.x + offset + (snake.Bullets.Count - 1) * _bulletsHorizontalDistance / 2f;

            while ((snake.MovementDirection > 0 && snake.Position.x < snakeMaxX || snake.MovementDirection < 0 && snake.Position.x > -snakeMaxX) && !cancellationToken.IsCancellationRequested) {
                snake.Position += new Vector2(Time.deltaTime * _snakeMinMovementSpeed * snake.MovementDirection, 0f);

                for (int i = 0; i < snake.Bullets.Count; i++) {
                    var bullet = snake.Bullets[i];

                    var x = snake.Position.x - snake.MovementDirection * _bulletsHorizontalDistance * i;
                    var y = snake.Position.y + GetSinePosition(x + snake.Offset, snake.SineDensity, snake.SineHeight);

                    var position = new Vector2(x, y);
                    var lookDirection = position - bullet.RawPosition;

                    bullet.RawPosition = position;
                    bullet.transform.up = lookDirection;
                }

                yield return Routine.NextFrame();
            }

            var direction = RandomEx.Sign;
            var awaiters = new List<RoutineAwaiter>();

            foreach (var bullet in snake.Bullets) {
                awaiters.Add(Routine.Run(RotateBulletRoutine(bullet, direction, cancellationToken)));

                direction = -direction;
            }

            yield return Routine.WaitForAll(awaiters);

            Routine.Run(SnakeShowGuideLinesRoutine(snake, cancellationToken));

            yield return Routine.WaitForSeconds(_bulletMovementDelaySeconds, cancellationToken);

            var speed = _bulletInitialMovementSpeed;

            while (!cancellationToken.IsCancellationRequested) {
                speed += Time.deltaTime * _bulletMovementAcceleration;
                if (speed > _bulletMaxMovementSpeed) {
                    speed = _bulletMaxMovementSpeed;
                }

                for (int i = snake.Bullets.Count - 1; i >= 0; i--) {
                    var bullet = snake.Bullets[i];

                    bullet.RawPosition3D += Time.deltaTime * speed * bullet.transform.up;

                    if (bullet.RawPosition.y <= DodgeBox.RawPosition.y + _bulletMinY || bullet.RawPosition.y >= DodgeBox.RawPosition.y + _bulletMaxY) {
                        Destroy(bullet.gameObject);
                        snake.Bullets.RemoveAt(i);
                    }
                }

                yield return Routine.NextFrame();
            }

            snake.Destroy();
        }

        private IEnumerator<Routine> RotateBulletRoutine(Bullet bullet, float direction, CancellationToken cancellationToken) {
            var startRotation = bullet.transform.eulerAngles.z;
            var targetRotation = startRotation + direction * 90;

            yield return Routine.DoOverTime(_bulletRotationTimeSeconds, cancellationToken, (t) => {
                var rotation = Mathf.LerpUnclamped(startRotation, targetRotation, Easing.OutBack(t, _bulletRotationEasingIntensity));

                bullet.transform.eulerAngles = bullet.transform.eulerAngles.But(z: rotation);
            });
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

        private IEnumerator<Routine> SnakeShowGuideLinesRoutine(Snake snake, CancellationToken cancellationToken) {
            var guidelines = new List<LineRenderer>();

            foreach (var bullet in snake.Bullets) {
                var line = Instantiate(_linePrefab);

                line.startWidth = _warningLinesWidth;
                line.positionCount = 2;
                line.SetPositions(new Vector3[] {
                    bullet.RawPosition3D,
                    bullet.RawPosition3D + bullet.transform.up * _warningLinesLength
                });

                guidelines.Add(line);
            }

            yield return Routine.DoOverTime(_warningLinesFadeInTimeSeconds, cancellationToken, (t) => {
                foreach (var line in guidelines) {
                    line.startColor = _warningLinesColor.But(a: t);
                    line.endColor = _warningLinesColor.But(a: 0f);
                }
            });

            yield return Routine.DoOverTime(_warningLinesFadeOutTimeSeconds, cancellationToken, (t) => {
                foreach (var line in guidelines) {
                    line.startColor = _warningLinesColor.But(a: 1f - t);
                    line.endColor = _warningLinesColor.But(a: 0f);
                }
            });

            foreach (var line in guidelines) {
                Destroy(line.gameObject);
            }

            guidelines.Clear();
        }

        private float GetSinePosition(float t, float sineDensity, float sineHeight) {
            return Mathf.Sin(t * Mathf.PI * sineDensity) * sineHeight;
        }

        private int SelectRowId() {
            var value = Random.value;
            var sum = 0f;

            for (int i = 0; i < rowsWeights.Length; i++) {
                if (rowsWeights[i] == 0f) {
                    continue;
                }

                sum += rowsWeights[i];

                if (value <= sum) {
                    return i;
                }
            }

            return 0;
        }

        private float GetRandomHeightOnRow(float rowId) {
            var fromY = DodgeBox.RawPosition.y - _snakesSpawnAreaSize.y / 2;
            var yStep = _snakesSpawnAreaSize.y / _rowsAmount;

            return Random.Range(fromY + yStep * rowId, fromY + yStep * (rowId + 1));
        }

        private void RecalculateRowWeights(int selectedId) {
            var cost = rowsWeights[selectedId] < _spawnCost
                ? rowsWeights[selectedId]
                : _spawnCost;

            rowsWeights[selectedId] -= cost;

            var part = cost / (rowsWeights.Length - 1);

            for (int i = 0; i < rowsWeights.Length; i++) {
                if (i != selectedId) {
                    rowsWeights[i] += part;
                }
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (_drawSnakeGizmos) {
                var sign = 1f;
                var basePosition = dodgeBox.transform.position;

                for (int i = 0; i < _maxBulletsPerSnake; i++) {
                    var positionX = basePosition.x + sign * _bulletsHorizontalDistance * i;
                    var positionY = GetSinePosition(positionX, _minSineDensity, _minSineHeight);

                    var position = basePosition + new Vector3(positionX, positionY);

                    var offsetPositionX = positionX - sign * 0.01f;
                    var offsetPositionY = GetSinePosition(offsetPositionX, _minSineDensity, _minSineHeight);

                    var offsetPosition = basePosition + new Vector3(offsetPositionX, offsetPositionY);

                    Gizmos.color = Color.purple;
                    Gizmos.DrawCube(position, new Vector3(0.25f, 0.25f));

                    Gizmos.color = Color.yellow;
                    Gizmos.DrawLine(position, position + (offsetPosition - position).normalized);
                }
            }

            if (_drawSpawnAreasGizmos) {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_snakesSpawnAreasHorisontalDistance, 0f), _snakesSpawnAreaSize);
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_snakesSpawnAreasHorisontalDistance, 0f), _snakesSpawnAreaSize);
            }

            if (_drawDespawnLinesGizmos) {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-10f, _bulletMinY), dodgeBox.transform.position + new Vector3(10f, _bulletMinY));
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-10f, _bulletMaxY), dodgeBox.transform.position + new Vector3(10f, _bulletMaxY));
            }

            if (_drawRows) {
                Gizmos.color = new Color(1f, 1f, 0f, 0.2f);

                var fromX = dodgeBox.transform.position.x - _snakesSpawnAreasHorisontalDistance + _snakesSpawnAreaSize.x / 2;
                var toX = dodgeBox.transform.position.x + _snakesSpawnAreasHorisontalDistance - _snakesSpawnAreaSize.x / 2;

                var fromY = dodgeBox.transform.position.y - _snakesSpawnAreaSize.y / 2;
                var yStep = _snakesSpawnAreaSize.y / _rowsAmount;

                for (int i = 0; i < _rowsAmount + 1; i++) {
                    var y = fromY + yStep * i;

                    Gizmos.DrawLine(new Vector3(fromX, y), new Vector3(toX, y));
                }
            }
        }

        private class Snake {
            public List<Bullet> Bullets { get; }

            public Vector2 Position { get; set; }
            public float MovementDirection { get; set; }
            public float MovementSpeed { get; set; }
            public float Offset { get; set; }

            public float SineDensity { get; set; }
            public float SineHeight { get; set; }

            public Snake(List<Bullet> bullets, Vector2 position, float movementDirection, float movementSpeed, float offset, float sineDensity, float sineHeight) {
                Bullets = bullets;
                Position = position;
                MovementDirection = movementDirection;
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
