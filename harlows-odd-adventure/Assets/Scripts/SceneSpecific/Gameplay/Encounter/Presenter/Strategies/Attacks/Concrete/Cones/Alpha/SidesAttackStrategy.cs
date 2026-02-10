using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "alpha-sides", menuName = "Project/Encounters/Attack/Traffic Cones/ALPHA/Sides", order = 0)]
    public class SidesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Area")]
        [SerializeField]
        private float _spawnAreaDistance;

        [SerializeField]
        private float _spawnAreaWidth;

        [SerializeField]
        private float _spawnAreaHeight;

        [SerializeField]
        private float _bulletsMaxX;

        [Header("Spawn Delay")]
        [SerializeField]
        private float _minBulletSpawnDelaySeconds;

        [SerializeField]
        private float _maxBulletSpawnDelaySeconds;

        [Header("Bullet Fade Animation")]
        [SerializeField]
        private float _bulletFadeInTimeSeconds;

        [SerializeField]
        private float _bulletFadeOutTimeSeconds;

        [Header("Bullet Properties")]
        [SerializeField, Min(0)]
        private float _smallBulletFrequency;

        [SerializeField]
        private float _bulletMovementSpeed;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _spreadRowsAmount;

        [SerializeField]
        private float _rowBlockTimeSeconds;

        [SerializeField]
        private float _nearbyRowsBlockTimeSeconds;

        [Header("Gizmos")]
        [SerializeField]
        private bool _drawRows;

        [SerializeField]
        private bool _drawBlocks;

        [SerializeField]
        private bool _drawBulletSpawnAreas;

        [SerializeField]
        private bool _drawBulletMaxX;

        private List<Bullet> bullets;

        private float[] leftRowsLastSpawnTimes;
        private float[] rightRowsLastSpawnTimes;

        protected override void OnValidate() {
            base.OnValidate();

            if (_minBulletSpawnDelaySeconds < 0) {
                _minBulletSpawnDelaySeconds = 0.001f;
            }

            if (_maxBulletSpawnDelaySeconds < _minBulletSpawnDelaySeconds) {
                _maxBulletSpawnDelaySeconds = _minBulletSpawnDelaySeconds;
            }

            if (leftRowsLastSpawnTimes?.Length != _spreadRowsAmount) {
                System.Array.Resize(ref leftRowsLastSpawnTimes, _spreadRowsAmount);
            }

            if (rightRowsLastSpawnTimes?.Length != _spreadRowsAmount) {
                System.Array.Resize(ref rightRowsLastSpawnTimes, _spreadRowsAmount);
            }

            var minMaxX = _spawnAreaDistance + _spawnAreaWidth / 2 + 0.00001f;
            if (_bulletsMaxX < minMaxX) {
                _bulletsMaxX = minMaxX;
            }
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();
            leftRowsLastSpawnTimes = new float[_spreadRowsAmount];
            rightRowsLastSpawnTimes = new float[_spreadRowsAmount];

            yield return Routine.WaitForAll(
                Routine.Run(SpawnBulletsRoutine(cancellationToken)),
                Routine.Run(HandleBulletsMovementRoutine(cancellationToken))
            );

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            var spawnedBullets = 1; // I don't want the small cone to be first
            var rightSide = Random.Range(0, 2) == 0;
            var rowHeight = _spawnAreaHeight / _spreadRowsAmount;
            var spawnAreaBottom = DodgeBox.RawPosition - new Vector2(0f, _spawnAreaHeight / 2);

            while (!cancellationToken.IsCancellationRequested) {
                var rows = rightSide 
                    ? rightRowsLastSpawnTimes 
                    : leftRowsLastSpawnTimes;

                var availableRowsIds = GetAvailableRowsIds(rows);
                if (availableRowsIds.Count == 0) {
                    yield return Routine.WaitForSeconds(0.1f, cancellationToken);
                    continue;
                }

                var rowId = availableRowsIds[Random.Range(0, availableRowsIds.Count)];
                rows[rowId] = Time.time + _rowBlockTimeSeconds;

                if (rowId - 1 >= 0) {
                    rows[rowId - 1] = Time.time + _nearbyRowsBlockTimeSeconds;
                }

                if (rowId + 1 < rows.Length) {
                    rows[rowId + 1] = Time.time + _nearbyRowsBlockTimeSeconds;
                }

                var horizontalOffset = rightSide ? _spawnAreaDistance : -_spawnAreaDistance;
                var bounds = new Bounds(spawnAreaBottom + new Vector2(horizontalOffset, (rowId + 1) * rowHeight - rowHeight / 2), new Vector3(_spawnAreaWidth, rowHeight));

                var position = bounds.RandomPosition();
                var rotation = Quaternion.Euler(0f, 0f, rightSide ? 90f : -90f);

                var bullet = Instantiate(_bulletPrefab, position, rotation);
                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                if (spawnedBullets % _smallBulletFrequency != 0) {
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                }

                bullets.Add(bullet);

                rightSide = !rightSide;
                spawnedBullets++;

                yield return Routine.WaitForSeconds(Random.Range(_minBulletSpawnDelaySeconds, _maxBulletSpawnDelaySeconds), cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += _bulletMovementSpeed * Time.deltaTime * bullet.transform.up;

                    if (Mathf.Abs(bullet.RawPosition.x) >= _bulletsMaxX) {
                        bullet.Alpha = _bulletFadeOutTimeSeconds > 0
                            ? bullet.Alpha - Time.deltaTime / _bulletFadeOutTimeSeconds
                            : 0f;

                        if (bullet.Alpha == 0) {
                            Destroy(bullet.gameObject);
                            bullets.RemoveAt(i);
                        }
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        private List<int> GetAvailableRowsIds(float[] times) {
            var result = new List<int>(times.Length); 

            for (int i = 0; i < times.Length; i++) {
                if (times[i] < Time.time) {
                    result.Add(i);
                }
            }

            return result;
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            // Draw rows 
            var step = _spawnAreaHeight / _spreadRowsAmount;
            var fromX = dodgeBox.transform.position.x - _spawnAreaDistance + _spawnAreaWidth / 2;
            var toX = dodgeBox.transform.position.x + _spawnAreaDistance - _spawnAreaWidth / 2;
            var startY = dodgeBox.transform.position.y - _spawnAreaHeight / 2;

            for (int i = 0; i < _spreadRowsAmount + 1; i++) {
                var y = startY + step * i;

                if (_drawBlocks && i != _spreadRowsAmount) {
                    Gizmos.color = new Color(1f, 0f, 0f, 0.8f);

                    if (leftRowsLastSpawnTimes != null && leftRowsLastSpawnTimes[i] >= Time.time) {
                        Gizmos.DrawCube(new Vector3(fromX + 0.125f, y + step / 2), new Vector3(0.25f, step * 0.95f));
                    }

                    if (rightRowsLastSpawnTimes != null && rightRowsLastSpawnTimes[i] >= Time.time) {
                        Gizmos.DrawCube(new Vector3(toX - 0.125f, y + step / 2), new Vector3(0.25f, step * 0.95f));
                    }
                }

                if (_drawRows) {
                    Gizmos.color = Color.yellow.But(a: 0.1f);
                    Gizmos.DrawLine(new Vector3(fromX, y), new Vector3(toX, y));
                }
            }

            if (_drawBulletSpawnAreas) {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_spawnAreaDistance, 0f), new Vector3(_spawnAreaWidth, _spawnAreaHeight));
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_spawnAreaDistance, 0f), new Vector3(_spawnAreaWidth, _spawnAreaHeight));
            }

            if (_drawBulletMaxX) {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(_bulletsMaxX, _spawnAreaHeight / 2), dodgeBox.transform.position + new Vector3(_bulletsMaxX, -_spawnAreaHeight / 2));
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-_bulletsMaxX, _spawnAreaHeight / 2), dodgeBox.transform.position + new Vector3(-_bulletsMaxX, -_spawnAreaHeight / 2));
            }
        }
    }
}
