using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "beta-rain", menuName = "Project/Encounters/Attack/Traffic Cones/BETA/Rain")]
    public class RainAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Area")]
        [SerializeField, Min(0f)]
        private float _spawnAreaVerticalDistance;

        [SerializeField]
        private Vector2 _spawnAreaSize;

        [SerializeField, Min(0f)]
        private float _despawnLineVerticalDistance;

        [Header("Spawn Properties")]
        [SerializeField, Min(0.001f)]
        private float _firstBulletSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _bulletSpawnDelaySeconds;

        [SerializeField, Min(1)]
        private int _bigBulletFrequency;

        [Header("Bullets Properties")]
        [SerializeField, Min(0f)]
        private float _maxHorizontalVelocity;

        [SerializeField, Min(0f)]
        private float _bulletInitialFallSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMaxFallSpeed;

        [SerializeField, Min(0f)]
        private float _bulletFallSpeedAcceleration;

        [Header("Visuals")]
        [SerializeField, Min(0.001f)]
        private float _bulletFadeInTimeSeconds;

        [Header("Fairness")]
        [SerializeField]
        private TimedFairnessLines _fairnessLines;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSpawnAreaGizmos = true;

        [SerializeField]
        private bool _drawColumnsGizmos = true;

        private List<BulletMetadata> bullets;
        
        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken = default) {
            bullets = new();
            _fairnessLines.Initialize();

            yield return Routine.WaitForAll(
                HandleConesMovementRoutine(cancellationToken),
                SpawnConesRoutine(cancellationToken)
            );

            foreach (var metadata in bullets) {
                metadata.Destroy();
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> SpawnConesRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSeconds(_firstBulletSpawnDelaySeconds, cancellationToken);

            var startPosition = DodgeBox.RawPosition + new Vector2(-_spawnAreaSize.x / 2f, _spawnAreaVerticalDistance - _spawnAreaSize.y / 2);
            var step = _spawnAreaSize.x / _fairnessLines.LinesAmount;

            var minY = DodgeBox.RawPosition.y + _spawnAreaVerticalDistance - _spawnAreaSize.y / 2f;
            var maxY = minY + _spawnAreaSize.y;

            var count = Random.Range(0, _bigBulletFrequency);

            while (!cancellationToken.IsCancellationRequested) {
                var id = _fairnessLines.SelectRandomIndexAndBlockLines();
                var minX = startPosition.x + step * id;
                var maxX = minX + step;

                var position = new Vector2(Random.Range(minX, maxX), Random.Range(minY, maxY));

                var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, 180f));
                if (count % _bigBulletFrequency == 0) {
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                }

                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                var velocity = new Vector2(Random.Range(-_maxHorizontalVelocity, _maxHorizontalVelocity), -_bulletInitialFallSpeed);

                bullets.Add(new BulletMetadata(bullet, velocity));

                count++;

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleConesMovementRoutine(CancellationToken cancellationToken = default) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var metadata = bullets[i];

                    metadata.Velocity += new Vector2(0f, Time.deltaTime * -_bulletFallSpeedAcceleration);
                    if (metadata.Velocity.y < -_bulletMaxFallSpeed) {
                        metadata.Velocity = metadata.Velocity.But(y: -_bulletMaxFallSpeed);
                    }

                    metadata.Bullet.RawPosition += Time.deltaTime * metadata.Velocity;

                    if (metadata.Bullet.RawPosition.y < DodgeBox.RawPosition.y - _despawnLineVerticalDistance) {
                        bullets.RemoveAt(i);
                        metadata.Destroy();
                    }
                }
                
                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (_drawSpawnAreaGizmos) {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(0f, _spawnAreaVerticalDistance), _spawnAreaSize);

                Gizmos.color = Color.red;
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-_spawnAreaSize.x / 2f, -_despawnLineVerticalDistance), dodgeBox.transform.position + new Vector3(_spawnAreaSize.x / 2f, -_despawnLineVerticalDistance));
            }

            if (_drawColumnsGizmos) {
                Gizmos.color = new Color(1f, 1f, 0f, 0.4f);
                var startPosition = dodgeBox.transform.position + new Vector3(-_spawnAreaSize.x / 2f, _spawnAreaVerticalDistance - _spawnAreaSize.y / 2);
                var step = _spawnAreaSize.x / _fairnessLines.LinesAmount;

                for (int i = 0; i < _fairnessLines.LinesAmount + 1; i++) {
                    var from = startPosition + new Vector3(step * i, 0f);
                    var to = (startPosition + new Vector3(step * i, 0f)).But(y: dodgeBox.transform.position.y - BoxSize.y / 2f);

                    Gizmos.DrawLine(from, to);
                }
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; private set; }
            public Vector2 Velocity { get; set; }

            public BulletMetadata(Bullet bullet, Vector2 velocity) {
                Bullet = bullet;
                Velocity = velocity;
            }

            public void Destroy() {
                Object.Destroy(Bullet.gameObject);
            }
        }
    }
}
