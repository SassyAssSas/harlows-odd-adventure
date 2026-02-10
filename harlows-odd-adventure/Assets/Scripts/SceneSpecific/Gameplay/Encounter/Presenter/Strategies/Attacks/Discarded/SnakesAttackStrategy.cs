using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;
using Violoncello.Extensions;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "snakes-attack-strategy", menuName = "Project/Encounters/Attack/DISCARDED/Snakes")]
    public class SnakesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField]
        private float _snakeSpawnDelaySeconds;

        [SerializeField]
        private int _snakesLength;

        [SerializeField]
        private float _snakesSpeed;

        [SerializeField]
        private float _snakeSineDensity;

        [SerializeField, Min(0)]
        private float _snakeSineIntensity;

        [SerializeField]
        private float _snakeTravelDistance;

        [Header("Fade Animation")]
        [SerializeField]
        private float _bulletFadeInTimeSeconds;

        [SerializeField]
        private float _snakeBulletsFadeInDelaySeconds;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            var margin = new Vector2(0.1f, -1.5f);

            var topRightPosition = DodgeBox.RoundPosition + DodgeBox.Size / 2 + Vector2.right * 2 + new Vector2(0f, 0.25f);
            var topLeftPosition = DodgeBox.RoundPosition + DodgeBox.Size.But(x: -DodgeBox.Size.x) / 2 + Vector2.left * 2 + margin.But(y: margin.y / 2) + new Vector2(0f, 0.25f);

            for (int i = 0; i < 3; i++) {
                Routine.Run(SpawnSnakeRoutine(topRightPosition + margin * i, false, cancellationToken));
            }

            for (int i = 0; i < 3; i++) {
                Routine.Run(SpawnSnakeRoutine(topLeftPosition + margin * i, true, cancellationToken));
            }

            yield break;
        }

        private IEnumerator<Routine> SpawnSnakeRoutine(Vector2 snakePosition, bool moveRight, CancellationToken cancellationToken) {
            var snake = new Snake();
            var directionSign = moveRight ? 1f : -1f;

            snake.Height = snakePosition.y;

            for (int i = 0; i < _snakesLength; i++) {
                var position = snakePosition + new Vector2(-directionSign * i * 0.8f, 0f);
                var rotation = Quaternion.Euler(0f, 0f, -directionSign * 90f);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                bullet.Alpha = 0f;

                snake.Bullets.Add(bullet);
            }

            var moveRoutineCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            if (moveRight) {
                Routine.Run(MoveSnakeRightRoutine(snake, moveRoutineCts.Token));
            }
            else {
                Routine.Run(MoveSnakeLeftRoutine(snake, moveRoutineCts.Token));
            }

            yield return Routine.NextFrame();

            Routine.Run(SnakeFadeInRoutine(snake, cancellationToken));

            yield return Routine.WaitUntil(() => snake.TravelledDistace > _snakeTravelDistance, cancellationToken);

            yield return Routine.WaitForSubroutine(SnakeFadeOutRoutine(snake, cancellationToken));

            moveRoutineCts.Cancel();
            moveRoutineCts.Dispose();

            foreach (var bullet in snake.Bullets) {
                Destroy(bullet.gameObject);
            }

            snake.Bullets.Clear();
        }

        private IEnumerator<Routine> SnakeFadeInRoutine(Snake snake, CancellationToken cancellationToken) {
            var awaiters = new List<RoutineAwaiter>();

            foreach (var bullet in snake.Bullets) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                awaiters.Add(Routine.Run(bullet.FadeInRoutine(0.5f, cancellationToken)));

                yield return Routine.WaitForSeconds(_snakeBulletsFadeInDelaySeconds, cancellationToken);
            }

            yield return Routine.WaitForAll(awaiters);
        }

        private IEnumerator<Routine> SnakeFadeOutRoutine(Snake snake, CancellationToken cancellationToken) {
            var awaiters = new List<RoutineAwaiter>();

            foreach (var bullet in snake.Bullets) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                awaiters.Add(Routine.Run(bullet.FadeOutRoutine(0.5f, cancellationToken)));

                yield return Routine.WaitForSeconds(_snakeBulletsFadeInDelaySeconds, cancellationToken);
            }

            yield return Routine.WaitForAll(awaiters);
        }

        private IEnumerator<Routine> MoveSnakeLeftRoutine(Snake snake, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                var deltaX = -_snakesSpeed * Time.deltaTime;

                foreach (var bullet in snake.Bullets) {
                    var x = bullet.RawPosition.x + deltaX;
                    var y = snake.Height + Mathf.Sin(bullet.RawPosition.x * _snakeSineDensity) * _snakeSineIntensity;

                    var previousPosition = bullet.RawPosition;
                    bullet.RawPosition = new Vector2(x, y);
                    bullet.transform.up = bullet.RawPosition - previousPosition;
                }
                
                snake.TravelledDistace += Mathf.Abs(deltaX);

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> MoveSnakeRightRoutine(Snake snake, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                var deltaX = _snakesSpeed * Time.deltaTime;

                foreach (var bullet in snake.Bullets) {
                    var x = bullet.RawPosition.x + deltaX;
                    var y = snake.Height + Mathf.Sin(bullet.RawPosition.x * _snakeSineDensity) * _snakeSineIntensity;

                    var previousPosition = bullet.RawPosition;
                    bullet.RawPosition = new Vector2(x, y);
                    bullet.transform.up = bullet.RawPosition - previousPosition;
                }

                snake.TravelledDistace += Mathf.Abs(deltaX);

                yield return Routine.NextFrame();
            }
        }

        private class Snake {
            public List<Bullet> Bullets { get; }  
            public float Height { get; set; }
            public float TravelledDistace { get; set; }

            public Snake() {
                Bullets = new();
            }
        }
    }
}
