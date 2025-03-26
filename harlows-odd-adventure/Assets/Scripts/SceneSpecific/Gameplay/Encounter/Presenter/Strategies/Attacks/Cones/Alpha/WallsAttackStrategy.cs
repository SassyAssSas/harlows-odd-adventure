using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "walls-attack-strategy", menuName = "Project/Attacks/Walls")]
    public class WallsAttackStrategy : AttackStrategy {
        [SerializeField]
        private PixelPerfectMonobehaviour _trafficConeBulletPrefab;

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
        private float _attackTimeSeconds;

        [SerializeField]
        private float _wallMargin;

        [SerializeField]
        private int _holeMarginBulletsAmount;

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

                var side = (Side)UnityEngine.Random.Range(0, 3);

                Routine.Run(SpawnWallRoutine(dodgeBox, side, cancellationToken));

                yield return Routine.WaitForSeconds(_wallSpawnDelayTimeSeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnWallRoutine(DodgeBox dodgeBox, Side side, CancellationToken cancellationToken) {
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

            var spawnedBullets = new List<BulletMetadata>();
            var holeIndex = Random.Range(_holeMarginBulletsAmount + 1, bulletsAmount - _holeMarginBulletsAmount * 2);

            for (int i = 0; i < bulletsAmount; i++) {
                if (i >= holeIndex && i < holeIndex + _holeSizeBulletAmount) {
                    continue;
                }

                var t = i / ((float)bulletsAmount - 1);

                var spawnPosition = Vector2.Lerp(startEdgePosition, endEdgePosition, t);
                var targetPosition = spawnPosition + movementDirection * dodgeBox.Size;

                var bullet = Instantiate(_trafficConeBulletPrefab, spawnPosition, spawnRotation, dodgeBox.transform);
                var metadata = new BulletMetadata(bullet, spawnPosition, targetPosition);

                spawnedBullets.Add(metadata);
            }

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _wallMovementTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _wallMovementTimeSeconds) 
                    : 1f;

                for (int i = 0; i < spawnedBullets.Count; i++) {
                    var metadata = spawnedBullets[i];

                    metadata.PixelPerfectComponent.RawPosition = Vector2.Lerp(metadata.SpawnPosition, metadata.TargetPosition, elapsedTime);
                }

                yield return Routine.NextFrame();
            }

            foreach (var metadata in spawnedBullets) {
                Destroy(metadata.PixelPerfectComponent.gameObject);
            }
        }

        private class BulletMetadata {
            public PixelPerfectMonobehaviour PixelPerfectComponent { get; }
            public Vector2 SpawnPosition { get; }
            public Vector2 TargetPosition { get; }

            public BulletMetadata(PixelPerfectMonobehaviour gameObject, Vector2 spawnPosition, Vector2 targetPosition) {
                PixelPerfectComponent = gameObject;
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
