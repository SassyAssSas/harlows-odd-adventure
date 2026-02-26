using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-patchouli", menuName = "Project/Encounters/Attack/Cameras/Patchouli")]
    public class CameraPatchouliAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Bullets Spawning")]
        [SerializeField, Min(0f)]
        private float _bulletsSpawnPositionsHorizontalDistance;

        [SerializeField, Min(0f)]
        private float _bulletsSpawnPositionsVerticallDistance;

        [SerializeField, Min(1)]
        private int _bulletsPerBatch;

        [Header("Bullets Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstBulletSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _bulletSpawnDelaySeconds;

        [Header("Bullets Movement")]
        [SerializeField, Min(0f)]
        private float _explosionInitialRadius;

        [SerializeField, Min(0f)]
        private float _bulletMovementSpeed;

        [Header("Lasers Spawning")]
        [SerializeField, Min(0f)]
        private float _lasersSpawnVerticalDistance;

        [Header("Lasers Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstLaserSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _laserSpawnDelaySeconds;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        private List<Bullet> bullets;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();

            yield return Routine.WaitForAll(
                SpawnBulletsRoutine(cancellationToken),
                HandleBulletsMovementRoutine(cancellationToken)
            );

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> SpawnLasersRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstLaserSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                
                
                yield return Routine.WaitForSeconds(_laserSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBulletSpawnDelaySeconds, cancellationToken);

            var count = 0f;

            while (!cancellationToken.IsCancellationRequested) {
                var shift = Mathf.FloorToInt(count) % 2 == 0;

                SpawnBulletsBatch(DodgeBox.RawPosition + new Vector2(_bulletsSpawnPositionsHorizontalDistance, _bulletsSpawnPositionsVerticallDistance), shift, false, cancellationToken);
                SpawnBulletsBatch(DodgeBox.RawPosition + new Vector2(-_bulletsSpawnPositionsHorizontalDistance, _bulletsSpawnPositionsVerticallDistance), shift, true, cancellationToken);

                count += 0.5f;

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken cancellationToken) {
            var cameraBounds = Camera.main.GetBounds(Vector2.one);

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += Time.deltaTime * _bulletMovementSpeed * bullet.transform.up;

                    if (!cameraBounds.Contains(bullet.RawPosition)) {
                        bullets.RemoveAt(i);
                        Destroy(bullet.gameObject);
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        private void SpawnBulletsBatch(Vector3 center, bool shift, bool flipX, CancellationToken cancellationToken) {
            var angleStep = 360f / _bulletsPerBatch;
            var halfAngleStep = angleStep / 2f;

            for (int i = 0; i < _bulletsPerBatch; i++) {
                var rotation = shift
                    ? Quaternion.Euler(0f, 0f, angleStep * i + halfAngleStep)
                    : Quaternion.Euler(0f, 0f, angleStep * i);
                var position = center + rotation * new Vector2(0f, _explosionInitialRadius);

                var bullet = Instantiate(_bulletPrefab, position, rotation);
                bullet.FlipX = flipX;

                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                bullets.Add(bullet);
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var markerSize = new Vector3(0.25f, 0.25f);
            Gizmos.color = Color.green;

            Gizmos.DrawCube(dodgeBox.transform.position + new Vector3(_bulletsSpawnPositionsHorizontalDistance, _bulletsSpawnPositionsVerticallDistance), markerSize);
            Gizmos.DrawCube(dodgeBox.transform.position + new Vector3(-_bulletsSpawnPositionsHorizontalDistance, _bulletsSpawnPositionsVerticallDistance), markerSize);
        }
    }
}
