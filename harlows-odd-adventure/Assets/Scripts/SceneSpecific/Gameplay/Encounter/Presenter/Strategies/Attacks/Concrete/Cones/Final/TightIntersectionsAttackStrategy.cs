using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "final-tight-intersections", menuName = "Project/Encounters/Attack/Traffic Cones/FINAL/Tight Intersections", order = 5)]
    public class TightIntersectionsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Area")]
        [SerializeField, Min(0f)]
        private float _spawnAreaHorizontalDistance;

        [SerializeField, Min(0f)]
        private float _spawnAreaHeight;

        [SerializeField, Min(0f)]
        private float _despawnLineDistance;

        [Header("Spawn Delay")]
        [SerializeField, Min(0f)]
        private float _columnSpawnDelay;

        [Header("Columns")]
        [SerializeField, Min(2)]
        private int _bulletsPerLine;

        [Header("Bullets Properties")]
        [SerializeField, Min(0f)]
        private float _bulletMovementSpeed;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        [SerializeField, Min(0f)]
        private float _bulletFadeOutTimeSeconds;

        [Header("Fairness")]
        [SerializeField, Min(0f)]
        private double _rowBlockTimeSeconds;

        [SerializeField, Min(0f)]
        private double _nearbyRowsBlockTimeSeconds;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSpawnArea = true;

        [SerializeField]
        private bool _drawSpawnRows = true;

        [SerializeField]
        private bool _drawDespawnLines = true;

        private double[] _rowsBlockTimes;
        private List<Bullet> bullets;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();
            _rowsBlockTimes = new double[_bulletsPerLine * 2];
            System.Array.Fill(_rowsBlockTimes, -1);

            yield return Routine.WaitForAll(
                SpawnColumnsRoutine(cancellationToken),
                SpawnRowsRoutine(cancellationToken),
                HandleBulletsRoutine(cancellationToken)
            );

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> SpawnColumnsRoutine(CancellationToken cancellationToken) {
            var offset = _spawnAreaHeight / (_bulletsPerLine * 2 + 2);

            while (!cancellationToken.IsCancellationRequested) {
                SpawnColumn(_spawnAreaHorizontalDistance, offset, 90f, cancellationToken);
                SpawnColumn(-_spawnAreaHorizontalDistance, -offset, -90f, cancellationToken);

                yield return Routine.WaitForSeconds(_columnSpawnDelay, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnRowsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_columnSpawnDelay / 2, cancellationToken);

            var offset = _spawnAreaHeight / (_bulletsPerLine * 2 + 2); 

            while (!cancellationToken.IsCancellationRequested) {
                var rowId = SelectRowId();

                if (rowId == -1) {
                    yield return Routine.WaitForSeconds(_columnSpawnDelay, cancellationToken);
                    continue;
                }

                var sign = rowId % 2 == 0 ? -1f : 1f;

                var position = DodgeBox.RawPosition + new Vector2(
                    sign * _spawnAreaHorizontalDistance,
                    -_spawnAreaHeight / 2f - offset + offset * 2f * rowId
                );

                var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, sign * 90f));
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                bullets.Add(bullet);

                yield return Routine.WaitForSeconds(_columnSpawnDelay, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBulletsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += Time.deltaTime * _bulletMovementSpeed * bullet.transform.up;

                    if (!bullet.IsFadingOut && (bullet.transform.up.x > 0 && bullet.RawPosition.x > DodgeBox.RawPosition.x + _despawnLineDistance || bullet.transform.up.x < 0 && bullet.RawPosition.x < DodgeBox.RawPosition.x - _despawnLineDistance)) {
                        Routine.Run(bullet.FadeOutRoutine(_bulletFadeOutTimeSeconds, cancellationToken));
                    }

                    if (bullet.Alpha == 0f) {
                        bullets.RemoveAt(i);
                        Destroy(bullet.gameObject, 0.1f);
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        private void SpawnColumn(float horizontalOffset, float verticalOffset, float angle, CancellationToken cancellationToken) {
            var step = _spawnAreaHeight / (_bulletsPerLine - 1);
            var firstPosition = DodgeBox.RawPosition + new Vector2(horizontalOffset, -_spawnAreaHeight / 2f + verticalOffset);

            for (int i = 0; i < _bulletsPerLine; i++) {
                var position = firstPosition + new Vector2(0f, step * i);
                var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, angle));
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                bullets.Add(bullet);
            }
        }

        private int SelectRowId() {
            var unblockedIds = Enumerable.Range(0, _rowsBlockTimes.Length)
                                         .Where(i => _rowsBlockTimes[i] <= Time.time)
                                         .ToList();

            if (unblockedIds.Count != 0) {
                var id = unblockedIds[Random.Range(0, unblockedIds.Count)];

                _rowsBlockTimes[id] = Time.timeAsDouble + _rowBlockTimeSeconds;

                if (id - 1 != -1) {
                    _rowsBlockTimes[id - 1] = Time.timeAsDouble + _nearbyRowsBlockTimeSeconds;
                }

                if (id + 1 != _rowsBlockTimes.Length) {
                    _rowsBlockTimes[id + 1] = Time.timeAsDouble + _nearbyRowsBlockTimeSeconds;
                }

                return id;
            }

            return -1;
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (_drawSpawnArea) {
                var offset = _spawnAreaHeight / (_bulletsPerLine * 2 + 2);

                Gizmos.color = Color.green;
                Gizmos.DrawLine(
                    dodgeBox.transform.position + new Vector3(-_spawnAreaHorizontalDistance, _spawnAreaHeight / 2f - offset),
                    dodgeBox.transform.position + new Vector3(-_spawnAreaHorizontalDistance, -_spawnAreaHeight / 2f - offset)
                );

                Gizmos.DrawLine(
                    dodgeBox.transform.position + new Vector3(_spawnAreaHorizontalDistance, _spawnAreaHeight / 2f + offset),
                    dodgeBox.transform.position + new Vector3(_spawnAreaHorizontalDistance, -_spawnAreaHeight / 2f + offset)
                );
            }

            if (_drawSpawnRows) {
                var offset = _spawnAreaHeight / (_bulletsPerLine * 2 + 2);

                Gizmos.color = Color.yellow;
                var step = _spawnAreaHeight / (_bulletsPerLine - 1);
                var firstPosition = dodgeBox.transform.position + new Vector3(_spawnAreaHorizontalDistance, -_spawnAreaHeight / 2f + offset);

                for (int i = 0; i < _bulletsPerLine; i++) {
                    var from = firstPosition + new Vector3(0f, step * i);
                    var to = from + new Vector3(-4f, 0f);

                    Gizmos.DrawLine(from, to);
                }

                firstPosition = dodgeBox.transform.position + new Vector3(-_spawnAreaHorizontalDistance, -_spawnAreaHeight / 2f - offset);
                for (int i = 0; i < _bulletsPerLine; i++) {
                    var from = firstPosition + new Vector3(0f, step * i);
                    var to = from + new Vector3(4f, 0f);

                    Gizmos.DrawLine(from, to);
                }
            }

            if (_drawDespawnLines) {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(
                    dodgeBox.transform.position + new Vector3(-_despawnLineDistance, BoxSize.y / 2),
                    dodgeBox.transform.position + new Vector3(-_despawnLineDistance, -BoxSize.y / 2)
                );

                Gizmos.DrawLine(
                    dodgeBox.transform.position + new Vector3(_despawnLineDistance, BoxSize.y / 2),
                    dodgeBox.transform.position + new Vector3(_despawnLineDistance, -BoxSize.y / 2)
                );
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; }
            public Vector2 Direction { get; set; }

            public BulletMetadata(Bullet bullet, Vector2 direction) {
                Bullet = bullet;
                Direction = direction;
            }

            public void Destroy() {
                Object.Destroy(Bullet.gameObject);
            }
        }
    }
}
