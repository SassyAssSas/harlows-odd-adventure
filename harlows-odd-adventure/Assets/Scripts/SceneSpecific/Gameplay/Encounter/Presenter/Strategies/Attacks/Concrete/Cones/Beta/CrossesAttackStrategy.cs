using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "beta-crosses", menuName = "Project/Encounters/Attack/Traffic Cones/BETA/Crosses", order = 1)]
    public class CrossesAttackStrategy : TimedAttackStrategy {
        [SerializeField, Min(0)]
        private float _delaySeconds;

        [SerializeField, Min(1)]
        private int _bulletsPerBatch;

        [SerializeField, Min(0)]
        private float _spawnDistance;

        [SerializeField, Min(0)]
        private float _bulletFadeTimeSeconds;

        [SerializeField, Min(0)]
        private float _bulletChargeTimeSeconds;

        [SerializeField, Min(0)]
        private float _bulletChargeDistance;

        [SerializeField, Min(0)]
        private float _bulletLifetime;

        [SerializeField, Min(0)]
        private float _maxMovementSpeed;

        [SerializeField, Min(0)]
        private float _maxSpeedAccelerationTimeSeconds;

        [SerializeField]
        private Bullet _prefab;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.WaitForAll(
                Routine.Run(SpawnBulletsRoutine(cancellationToken))
            );
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                Routine.Run(SpawnBatchRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(_delaySeconds);
            }
        }

        private IEnumerator<Routine> SpawnBatchRoutine(CancellationToken cancellationToken) {
            var step = 360f / _bulletsPerBatch;
            var angle = Random.Range(0f, step); // Adding bias

            var bullets = new BulletMetadata[_bulletsPerBatch];

            for (int i = 0; i < _bulletsPerBatch; i++) {
                var position = Soul.RawPosition + (Vector2)(Quaternion.Euler(0f, 0f, angle) * new Vector2(0f, _spawnDistance));
                var rotation = Quaternion.Euler(0f, 0f, angle + 180f);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.Alpha = 0f;
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                var direction = (Soul.RawPosition - position).normalized;
                var chargePosition = position - direction * _bulletChargeDistance;

                bullets[i] = new BulletMetadata(bullet, direction, position, chargePosition);

                angle += step;
            }

            Routine.Run(BulletsFadeIn(cancellationToken, bullets));

            var elapsedTime = 0f;

            while (elapsedTime != 1 && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletFadeTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletChargeTimeSeconds)
                    : 1f;

                var t = Easing.OutCubic(elapsedTime);

                foreach (var meta in bullets) {
                    meta.Bullet.RawPosition = Vector2.Lerp(meta.SpawnPosition, meta.ChargePosition, t);
                }

                yield return Routine.NextFrame();
            }

            elapsedTime = 0f;

            while (elapsedTime != 1 && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletLifetime > 0f
                   ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletLifetime)
                   : 1f;

                var speedT = _maxSpeedAccelerationTimeSeconds > 0
                    ? elapsedTime / _maxSpeedAccelerationTimeSeconds
                    : 1f;

                var speed = Mathf.Lerp(0f, _maxMovementSpeed, speedT);

                foreach (var meta in bullets) {
                    meta.Bullet.RawPosition += speed * Time.deltaTime * meta.Direction;
                }

                yield return Routine.NextFrame();
            }

            yield return Routine.WaitForSubroutine(BulletsFadeOut(cancellationToken, bullets));

            foreach (var meta in bullets) {
                Destroy(meta.Bullet.gameObject);
            }
        }

        private IEnumerator<Routine> BulletsFadeIn(CancellationToken cancellationToken, params BulletMetadata[] bullets) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletFadeTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletFadeTimeSeconds)
                    : 1f;

                foreach (var meta in bullets) {
                    meta.Bullet.Alpha = elapsedTime;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> BulletsFadeOut(CancellationToken cancellationToken, params BulletMetadata[] bullets) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletFadeTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletFadeTimeSeconds)
                    : 1f;

                foreach (var meta in bullets) {
                    meta.Bullet.Alpha = 1f - elapsedTime;
                } 

                yield return Routine.NextFrame();
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; private set; }
            public Vector2 Direction { get; set; }
            public Vector2 SpawnPosition { get; set; }
            public Vector2 ChargePosition { get; set; }

            public BulletMetadata(Bullet bullet, Vector2 direction, Vector2 spawnPosition, Vector2 chargePosition) {
                Bullet = bullet;
                Direction = direction;
                SpawnPosition = spawnPosition;
                ChargePosition = chargePosition;
            }
        }
    }
}
