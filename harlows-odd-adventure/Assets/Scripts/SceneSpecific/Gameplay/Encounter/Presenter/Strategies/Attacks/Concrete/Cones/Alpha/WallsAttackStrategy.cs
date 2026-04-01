using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "alpha-walls", menuName = "Project/Encounters/Attack/Traffic Cones/ALPHA/Walls")]
    public class WallsAttackStrategy : AttackStrategy {
        [SerializeField]
        private ConeBullet _trafficConeBulletPrefab;

        [Header("Spawning")]
        [SerializeField]
        private int _wallsAmount;

        [SerializeField]
        private float _wallMargin;

        [Header("Spawn Delays")]
        [SerializeField]
        private float _wallSpawnDelayTimeSeconds;

        [Header("Wall Properties")]
        [SerializeField]
        private float _wallMovementTimeSeconds;

        [SerializeField]
        private int _bulletsPerWall;

        [SerializeField]
        private int _holeSizeBulletAmount;

        [SerializeField]
        private int _holeMarginBulletsAmount;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBullet = 1;

        [Header("Visuals")]
        [SerializeField]
        private float _bulletsFadeInTimeSeconds;

        [SerializeField]
        private float _bulletsFadeOutTimeSeconds;
       
        private Side previousSide;
        private int previousHoleId = 2;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken = default) {
            for (int i = 0; i < _wallsAmount; i++) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                Routine.Run(RunWallLifecycleRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(_wallSpawnDelayTimeSeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> RunWallLifecycleRoutine(CancellationToken cancellationToken) {
            var side = PickNonRepeatingSide();
            var bullets = SpawnRandomWall(side);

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

        private List<BulletMetadata> SpawnRandomWall(Side side) {
            Vector2 startEdgePosition;
            Vector2 endEdgePosition;

            Vector2 movementDirection;
            Quaternion spawnRotation;

            int bulletsAmount;

            switch (side) {
                case Side.Top:
                    startEdgePosition = DodgeBox.RoundPosition + new Vector2(-DodgeBox.Size.x + _wallMargin, DodgeBox.Size.y) / 2;
                    endEdgePosition = DodgeBox.RoundPosition + new Vector2(DodgeBox.Size.x - _wallMargin, DodgeBox.Size.y) / 2;
                    movementDirection = Vector2.down;
                    spawnRotation = Quaternion.Euler(0f, 0f, 180f);
                    bulletsAmount = _bulletsPerWall;
                    break;
                case Side.Bottom:
                    startEdgePosition = DodgeBox.RoundPosition + new Vector2(-DodgeBox.Size.x + _wallMargin, -DodgeBox.Size.y) / 2;
                    endEdgePosition = DodgeBox.RoundPosition + new Vector2(DodgeBox.Size.x - _wallMargin, -DodgeBox.Size.y) / 2;
                    movementDirection = Vector2.up;
                    spawnRotation = Quaternion.Euler(0f, 0f, 0f);
                    bulletsAmount = _bulletsPerWall;
                    break;
                case Side.Left:
                    startEdgePosition = DodgeBox.RoundPosition + new Vector2(-DodgeBox.Size.x, DodgeBox.Size.y - _wallMargin) / 2;
                    endEdgePosition = DodgeBox.RoundPosition + new Vector2(-DodgeBox.Size.x, -DodgeBox.Size.y + _wallMargin) / 2;
                    movementDirection = Vector2.right;
                    spawnRotation = Quaternion.Euler(0f, 0f, -90f);
                    bulletsAmount = _bulletsPerWall;
                    break;
                case Side.Right:
                    startEdgePosition = DodgeBox.RoundPosition + new Vector2(DodgeBox.Size.x, DodgeBox.Size.y - _wallMargin) / 2;
                    endEdgePosition = DodgeBox.RoundPosition + new Vector2(DodgeBox.Size.x, -DodgeBox.Size.y + _wallMargin) / 2;
                    movementDirection = Vector2.left;
                    spawnRotation = Quaternion.Euler(0f, 0f, 90f);
                    bulletsAmount = _bulletsPerWall;
                    break;
                default:
                    throw new NotImplementedException($"Unhandled case: {side}");
            }

            var bullets = new List<BulletMetadata>();

            var overlappingHoleId = GetOverlappingHoleId(previousHoleId, previousSide, side);
            var holeId = UnityEngine.Random.Range(_holeMarginBulletsAmount, bulletsAmount - _holeMarginBulletsAmount - 1);

            if (holeId == overlappingHoleId) {
                holeId++;
            }

            for (int i = 0; i < bulletsAmount; i++) {
                if (i >= holeId && i < holeId + _holeSizeBulletAmount) {
                    continue;
                }

                var t = i / ((float)bulletsAmount - 1);

                var spawnPosition = Vector2.Lerp(startEdgePosition, endEdgePosition, t);
                var targetPosition = spawnPosition + movementDirection * DodgeBox.Size;

                var bullet = Instantiate(_trafficConeBulletPrefab, spawnPosition, spawnRotation, DodgeBox.transform);
                bullet.SetLocalScale(2);
                bullet.TensionPoints = _tensionPointsPerBullet;

                if (i + 1 != holeId && i - 1 != holeId) {
                    bullet.SetFullWidthHitboxSize();
                }

                var metadata = new BulletMetadata(bullet, spawnPosition, targetPosition);

                bullets.Add(metadata);
            }

            previousHoleId = holeId;

            return bullets;
        }

        private IEnumerator<Routine> AnimateFadeInRoutine(List<BulletMetadata> bullets, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletsFadeInTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletsFadeInTimeSeconds)
                    : 1f;

                for (int i = 0; i < bullets.Count; i++) {
                    var metadata = bullets[i];

                    metadata.Bullet.Alpha = elapsedTime;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateFadeOutRoutine(List<BulletMetadata> bullets, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletsFadeInTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletsFadeOutTimeSeconds)
                    : 1f;

                for (int i = 0; i < bullets.Count; i++) {
                    var metadata = bullets[i];

                    metadata.Bullet.Alpha = 1f - elapsedTime;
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

        private int GetOverlappingHoleId(int holeId, Side a, Side b) {
            if (Mathf.Abs((int)a - (int)b) == 2) { // opposite walls
                return _bulletsPerWall - holeId;
            }
            else {
                return holeId;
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
            Left = 1,
            Bottom = 2,
            Right = 3
        }
    }
}
