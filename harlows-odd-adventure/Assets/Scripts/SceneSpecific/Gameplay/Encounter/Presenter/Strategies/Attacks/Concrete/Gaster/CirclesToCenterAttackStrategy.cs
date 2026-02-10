using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-whirlpool-attack-strategy", menuName = "Project/Encounters/Attack/Gaster/Whirlpool")]
    public class CirclesToCenterAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private GasterBlaster _gasterBlaster;

        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private float _spawnRadius;

        [SerializeField, Min(1)]
        private int _spawnersAmount;

        [SerializeField]
        private float _rotationSpeed;

        [SerializeField]
        private float _bulletMovementSpeed;

        [SerializeField]
        private float _bulletFadeInTimeSeconds;

        [SerializeField, Min(0.001f)]
        private float _bulletSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _gasterBlasterSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _gasterShootDelaySeconds;

        [SerializeField]
        private Group<PositionDirectionPair>[] _gasterBlasterSpawns;

        private List<Bullet> bullets;
        private List<Vector2> spawnersPositions;

        protected override void OnValidate() {
            base.OnValidate();

            _gasterBlasterSpawns ??= System.Array.Empty<Group<PositionDirectionPair>>();

            for (int i = 0; i < _gasterBlasterSpawns.Length; i++) {
                _gasterBlasterSpawns[i] ??= new();
            }
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();
            spawnersPositions = new(_spawnersAmount);

            yield return Routine.WaitForAll(
                Routine.Run(HandleSpawnersRotation(cancellationToken)),
                Routine.Run(HandleBulletsMovement(cancellationToken)),
                Routine.Run(HandleBulletSpawningRoutine(cancellationToken)),
                Routine.Run(HandleBlastersRoutine(cancellationToken))
            );
            
            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            spawnersPositions.Clear();
            bullets.Clear();
        }

        private IEnumerator<Routine> HandleBulletSpawningRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var position in spawnersPositions) {
                    var bullet = Instantiate(_bulletPrefab, position, new());
                    bullet.transform.up = DodgeBox.RawPosition - bullet.RawPosition;
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                    Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                    bullets.Add(bullet);
                }

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBlastersRoutine(CancellationToken cancellationToken) {
            var previousGroupId = -1;

            yield return Routine.WaitForSeconds(_gasterBlasterSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                var groupId = Random.Range(0, _gasterBlasterSpawns.Length - 1);
                if (groupId >= previousGroupId) {
                    groupId++;
                }

                var group = _gasterBlasterSpawns[groupId];
                var pair = group[Random.Range(0, group.Length)];

                previousGroupId = groupId;

                var blaster = Instantiate(_gasterBlaster, DodgeBox.RawPosition + pair.OffScreenSpawnPosition, new());
                blaster.Initialize(AudioPlayer);
                blaster.transform.localScale = new Vector3(2f, 2f, 1f);

                var spawnPosition = DodgeBox.RawPosition + pair.OffScreenSpawnPosition;
                var targetPosition = DodgeBox.RawPosition + pair.ShootPosition;

                yield return Routine.WaitForSubroutine(blaster.PerformRoutine(spawnPosition, targetPosition, pair.Rotation + 180f, pair.Rotation, _gasterShootDelaySeconds, cancellationToken));

                yield return Routine.WaitForSeconds(_gasterBlasterSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleSpawnersRotation(CancellationToken cancellationToken) {
            var step = 360f / _spawnersAmount;
            var offset = 0f;
            var radius = new Vector2(0f, _spawnRadius);

            for (int i = 0; i < _spawnersAmount; i++) {
                spawnersPositions.Add(DodgeBox.RawPosition3D + Quaternion.Euler(0f, 0f, step * i) * radius);
            }

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < spawnersPositions.Count; i++) {
                    spawnersPositions[i] = DodgeBox.RawPosition3D + Quaternion.Euler(0f, 0f, step * i + offset) * radius;
                }

                offset += _rotationSpeed * Time.deltaTime;

                if (offset > 360f) {
                    offset -= 360f;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> HandleBulletsMovement(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += _bulletMovementSpeed * Time.deltaTime * bullet.transform.up;

                    var distance = Vector3.Distance(bullet.RawPosition, DodgeBox.RawPosition);

                    if (distance < 0.05f) {
                        bullets.RemoveAt(i);
                        Destroy(bullet.gameObject);
                        continue;
                    }

                    if (distance < 0.5f) {
                        var t = distance * 2;

                        bullet.transform.localScale = new Vector2(2f, 2f) * t;
                        bullet.Alpha = t;
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(dodgeBox.transform.position, _spawnRadius);

            Gizmos.color = Color.yellow;

            if (spawnersPositions != null) {
                foreach (var position in spawnersPositions) {
                    Gizmos.DrawSphere(position, 0.1f);
                }
            }

            foreach (var group in _gasterBlasterSpawns) {
                foreach (var pair in group) {
                    Gizmos.color = Color.red;

                    var shootPosition = (Vector2)dodgeBox.transform.position + pair.ShootPosition;
                    var spawnPosition = (Vector2)dodgeBox.transform.position + pair.OffScreenSpawnPosition;

                    Gizmos.DrawCube(shootPosition, new Vector3(0.2f, 0.2f));
                    Gizmos.DrawLine(shootPosition, shootPosition + (Vector2)(Quaternion.Euler(0f, 0f, -pair.Rotation) * Vector2.up));

                    Gizmos.color = Color.white;

                    Gizmos.DrawCube(spawnPosition, new Vector3(0.2f, 0.2f));
                    Gizmos.DrawLine(shootPosition, spawnPosition);
                }
            }
        }

        [System.Serializable]
        private class Group<T> : IEnumerable<T> { // Nested lists/arrays serialization doesn't work but this does
            [SerializeField]
            private T[] values = System.Array.Empty<T>();

            public int Length => values.Length;

            public T this[int i] {
                get => values[i];
            }

            IEnumerator<T> IEnumerable<T>.GetEnumerator() {
                return ((IEnumerable<T>)values).GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator() {
                return values.GetEnumerator();
            }
        }

        [System.Serializable]
        private class PositionDirectionPair {
            [field: SerializeField]
            public Vector2 ShootPosition { get; set; }

            [field: SerializeField]
            public Vector2 OffScreenSpawnPosition { get; set; }

            [field: SerializeField]
            public float Rotation { get; set; }
        }
    }
}
