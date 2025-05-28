using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "walls-attack-strategy", menuName = "Project/Attacks/Walls")]
    public class WallsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _trafficConeBulletPrefab;

        [SerializeField]
        private int _wallsAmount;

        [SerializeField]
        private int _bulletsPerHorizontalWall;

        [SerializeField]
        private int _bulletsPerVerticalWall;

        [SerializeField]
        private int _holeSizeBulletAmount;

        [SerializeField]
        private float _wallSpawnDelayTimeSeconds;

        [SerializeField]
        private float _wallMovementTimeSeconds;

        [SerializeField]
        private float _bulletsFadeInTimeSeconds;

        [SerializeField]
        private float _attackTimeSeconds;

        [SerializeField]
        private float _wallMargin;

        [SerializeField]
        private int _holeMarginBulletsAmount;

        private Side previousSide;

        public override IEnumerator<Routine> PerformAttackRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default) {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(PerformAttackInternalRoutine(dodgeBox, soul, cts.Token));

            yield return Routine.WaitForSeconds(_attackTimeSeconds);

            cts.Cancel();
            cts.Dispose();
        }

        private IEnumerator<Routine> PerformAttackInternalRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default) {
            for (int i = 0; i < _wallsAmount; i++) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                Routine.Run(RunWallLifecycleRoutine(dodgeBox, cancellationToken));

                yield return Routine.WaitForSeconds(_wallSpawnDelayTimeSeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> RunWallLifecycleRoutine(DodgeBox dodgeBox, CancellationToken cancellationToken) {
            var side = PickNonRepeatingSide();
            var bullets = SpawnRandomWall(dodgeBox, side);

            Routine.Run(AnimateFadeInRoutine(bullets, cancellationToken));

            yield return Routine.WaitForSubroutine(MoveBulletsRoutine(bullets, cancellationToken));

            yield return Routine.WaitForSubroutine(AnimateFadeOutRoutine(bullets, cancellationToken));

            foreach (var metadata in bullets) {
                Destroy(metadata.Bullet.gameObject);
            }
        }

        private Side PickNonRepeatingSide() {
            var side = (Side)UnityEngine.Random.Range(0, 3);
            if (side == previousSide) {
                side = side switch {
                    Side.Top => Side.Bottom,
                    Side.Bottom => Side.Left,
                    Side.Left => Side.Right,
                    Side.Right => Side.Top,
                    _ => throw new NotImplementedException($"Unhandled case: {side}")
                };
            }

            previousSide = side;

            return side;
        }

        private List<BulletMetadata> SpawnRandomWall(DodgeBox dodgeBox, Side side) {
            Vector2 startEdgePosition;
            Vector2 endEdgePosition;

            Vector2 movementDirection;
            Quaternion spawnRotation;

            int bulletsAmount;

            switch (side) {
                case Side.Top:
                    startEdgePosition = dodgeBox.RoundPosition + new Vector2(-dodgeBox.Size.x + _wallMargin, dodgeBox.Size.y) / 2;
                    endEdgePosition = dodgeBox.RoundPosition + new Vector2(dodgeBox.Size.x - _wallMargin, dodgeBox.Size.y) / 2;
                    movementDirection = Vector2.down;
                    spawnRotation = Quaternion.Euler(0f, 0f, 180f);
                    bulletsAmount = _bulletsPerHorizontalWall;
                    break;
                case Side.Bottom:
                    startEdgePosition = dodgeBox.RoundPosition + new Vector2(-dodgeBox.Size.x + _wallMargin, -dodgeBox.Size.y) / 2;
                    endEdgePosition = dodgeBox.RoundPosition + new Vector2(dodgeBox.Size.x - _wallMargin, -dodgeBox.Size.y) / 2;
                    movementDirection = Vector2.up;
                    spawnRotation = Quaternion.Euler(0f, 0f, 0f);
                    bulletsAmount = _bulletsPerHorizontalWall;
                    break;
                case Side.Left:
                    startEdgePosition = dodgeBox.RoundPosition + new Vector2(-dodgeBox.Size.x, dodgeBox.Size.y - _wallMargin) / 2;
                    endEdgePosition = dodgeBox.RoundPosition + new Vector2(-dodgeBox.Size.x, -dodgeBox.Size.y + _wallMargin) / 2;
                    movementDirection = Vector2.right;
                    spawnRotation = Quaternion.Euler(0f, 0f, -90f);
                    bulletsAmount = _bulletsPerVerticalWall;
                    break;
                case Side.Right:
                    startEdgePosition = dodgeBox.RoundPosition + new Vector2(dodgeBox.Size.x, dodgeBox.Size.y - _wallMargin) / 2;
                    endEdgePosition = dodgeBox.RoundPosition + new Vector2(dodgeBox.Size.x, -dodgeBox.Size.y + _wallMargin) / 2;
                    movementDirection = Vector2.left;
                    spawnRotation = Quaternion.Euler(0f, 0f, 90f);
                    bulletsAmount = _bulletsPerVerticalWall;
                    break;
                default:
                    throw new System.NotImplementedException($"Unhandled case: {side}");
            }

            var bullets = new List<BulletMetadata>();
            var holeIndex = UnityEngine.Random.Range(1, bulletsAmount - _holeMarginBulletsAmount - 2);

            for (int i = 0; i < bulletsAmount; i++) {
                if (i >= holeIndex && i < holeIndex + _holeSizeBulletAmount) {
                    continue;
                }

                var t = i / ((float)bulletsAmount - 1);

                var spawnPosition = Vector2.Lerp(startEdgePosition, endEdgePosition, t);
                var targetPosition = spawnPosition + movementDirection * dodgeBox.Size;

                var bullet = Instantiate(_trafficConeBulletPrefab, spawnPosition, spawnRotation, dodgeBox.transform);
                var metadata = new BulletMetadata(bullet, spawnPosition, targetPosition);

                bullets.Add(metadata);
            }

            return bullets;
        }

        private IEnumerator<Routine> AnimateFadeInRoutine(List<BulletMetadata> bullets, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _wallMovementTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletsFadeInTimeSeconds)
                    : 1f;

                for (int i = 0; i < bullets.Count; i++) {
                    var metadata = bullets[i];

                    metadata.Bullet.SpriteRenderer.color = metadata.Bullet.SpriteRenderer.color.But(a: elapsedTime);
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateFadeOutRoutine(List<BulletMetadata> bullets, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _wallMovementTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletsFadeInTimeSeconds)
                    : 1f;

                for (int i = 0; i < bullets.Count; i++) {
                    var metadata = bullets[i];

                    metadata.Bullet.SpriteRenderer.color = metadata.Bullet.SpriteRenderer.color.But(a: 1f - elapsedTime);
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> MoveBulletsRoutine(List<BulletMetadata> bullets, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _wallMovementTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _wallMovementTimeSeconds)
                    : 1f;

                for (int i = 0; i < bullets.Count; i++) {
                    var metadata = bullets[i];
                    var t = Easing.InBack(elapsedTime);

                    metadata.Bullet.RawPosition = Vector2.LerpUnclamped(metadata.SpawnPosition, metadata.TargetPosition, t);
                }

                yield return Routine.NextFrame();
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; }
            public Vector2 SpawnPosition { get; }
            public Vector2 TargetPosition { get; }
            
            public BulletMetadata(Bullet bullet, Vector2 spawnPosition, Vector2 targetPosition) {
                Bullet = bullet;
                SpawnPosition = spawnPosition;
                TargetPosition = targetPosition;
            }
        }

        private enum Side {
            Top = 0,
            Bottom = 1,
            Left = 2,
            Right = 3
        }
    }
}
