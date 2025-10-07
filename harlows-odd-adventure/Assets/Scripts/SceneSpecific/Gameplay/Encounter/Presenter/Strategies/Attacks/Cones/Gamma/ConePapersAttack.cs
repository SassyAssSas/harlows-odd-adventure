using JetBrains.Annotations;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "cone-papers-attack-strategy", menuName = "Project/Attacks/Gamma Cone/Berdly Papers")]
    public class ConePapersAttack : TimedAttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField]
        private Bounds[] _waveSpawnBounds;

        [SerializeField]
        private int _wavesAmount;

        [SerializeField]
        private int _bulletsPerWave;

        [SerializeField]
        private float _waveSpawnDelaySeconds;

        [SerializeField]
        private float _bulletFadeInTimeSeconds;

        [SerializeField]
        private float _bulletRotateTimeSeconds;

        [SerializeField]
        private float _bulletSpawnDelaySeconds;

        [SerializeField]
        private float _bulletSendDelaySeconds;

        [SerializeField]
        private float _bulletLifeTimeSeconds;

        [SerializeField]
        private float _bulletMaxMovementSpeed;

        [SerializeField]
        private float _bulletSpeedAcceleration;

        [SerializeField]
        private float _bulletBiasStep;

        private int previousBoundsId;

        protected override void OnValidate() {
            base.OnValidate();

            _waveSpawnBounds ??= System.Array.Empty<Bounds>();
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            previousBoundsId = -1;

            for (int i = 0; i < _wavesAmount; i++) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                Routine.Run(SendWaveRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(_waveSpawnDelaySeconds, cancellationToken);
            }

            yield return Routine.WaitUntil(() => cancellationToken.IsCancellationRequested);
        }

        private IEnumerator<Routine> SendWaveRoutine(CancellationToken cancellationToken) {
            var bullets = new List<BulletMetadata>();

            var boundsId = Random.Range(0, _waveSpawnBounds.Length);

            if (_waveSpawnBounds.Length > 1 && boundsId == previousBoundsId) {
                // Randomly selects either the next or the previous position in the array. Cycles on overflow
                boundsId = Random.Range(0, 2) == 0
                    ? boundsId - 1 < 0 
                        ? _waveSpawnBounds.Length - 1
                        : boundsId - 1
                    : boundsId + 1 == _waveSpawnBounds.Length
                        ? 0
                        : boundsId + 1;
            }

            var bounds = _waveSpawnBounds[boundsId];

            var awaiters = new List<RoutineAwaiter>();

            for (int i = 0; i < _bulletsPerWave; i++) {
                var position = DodgeBox.RoundPosition3D + bounds.center + new Vector3(Random.Range(-bounds.extents.x, bounds.extents.x), Random.Range(-bounds.extents.y, bounds.extents.y));
                var rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                var metadata = new BulletMetadata(bullet);

                bullets.Add(metadata);

                var awaiter = Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                awaiters.Add(awaiter);

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds);
            }

            yield return Routine.WaitForAll(awaiters);

            awaiters.Clear();

            for (int i = 0; i < bullets.Count; i++) {
                var metadata = bullets[i];
                var maxBias = i * _bulletBiasStep;

                var awaiter = Routine.Run(SendBulletTowardsSoulRoutine(metadata, maxBias, cancellationToken));

                awaiters.Add(awaiter);

                yield return Routine.WaitForSeconds(_bulletSendDelaySeconds, cancellationToken);
            }

            yield return Routine.WaitForAll(awaiters);

            foreach (var metadata in bullets) {
                Destroy(metadata.Bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> SendBulletTowardsSoulRoutine(BulletMetadata metadata, float maxBias, CancellationToken cancellationToken) {
            var bullet = metadata.Bullet;

            var startRotation = bullet.transform.eulerAngles.z;
            var targetRotation = Vector2.SignedAngle(Vector2.up, Soul.RawPosition - bullet.RawPosition) + Random.Range(-maxBias, maxBias);

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletRotateTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletRotateTimeSeconds)
                    : 1f;

                var t = Easing.InOutBack(elapsedTime);

                bullet.transform.eulerAngles = new Vector3(0f, 0f, Mathf.LerpUnclamped(startRotation, targetRotation, t));

                yield return Routine.NextFrame();
            }

            elapsedTime = 0f;
            var movementSpeed = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletLifeTimeSeconds > 0
                        ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletLifeTimeSeconds)
                        : 1f;

                movementSpeed += _bulletSpeedAcceleration * Time.deltaTime;

                if (movementSpeed > _bulletMaxMovementSpeed) {
                    movementSpeed = _bulletMaxMovementSpeed;
                }

                bullet.transform.position += movementSpeed * Time.deltaTime * bullet.transform.up;

                yield return Routine.NextFrame();
            }
        } 

        private class BulletMetadata {
            public Bullet Bullet { get; }
            public Vector2 Direction { get; set; }

            public BulletMetadata(Bullet bullet) {
                Bullet = bullet;
            }

            public BulletMetadata(Bullet bullet, Vector2 direction) {
                Bullet = bullet;
                Direction = direction;
            }
        }
    }
}
