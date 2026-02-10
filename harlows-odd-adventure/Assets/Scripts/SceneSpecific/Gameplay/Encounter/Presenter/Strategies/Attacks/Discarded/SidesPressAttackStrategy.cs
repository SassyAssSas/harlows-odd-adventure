using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "side-walls-press-attack-strategy", menuName = "Project/Encounters/Attack/DISCARDED/Side Walls Press")]
    public class SidesPressAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField]
        private int _bulletsPerWall;

        [SerializeField]
        private float _verticalMargin;
        private Vector2 VerticalMargin => new Vector2(0f, _verticalMargin);

        [SerializeField]
        private float _horizontalOffset;
        private Vector2 HorizontalOffset => new Vector2(_horizontalOffset, 0);

        [SerializeField]
        private float _wallWaveIntensity;

        [SerializeField]
        private float _wallWaveDensity;

        [SerializeField]
        private float _wallWaveSpeed;

        [SerializeField]
        private float _bulletMaxSpeed;

        [SerializeField, Min(0)]
        private float _bulletAccelerationTimeSeconds;

        [SerializeField]
        private float _bulletLifeTime;

        [SerializeField]
        private float _shotsBeforeLongDelay;

        [SerializeField]
        private float _shootDelayTimeSeconds;

        [SerializeField]
        private float _shootLongDelayTimeSeconds;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            var leftWall = SpawnLeftWall();
            var rightWall = SpawnRightWall();

            leftWall.Hide();
            rightWall.Hide();

            Routine.Run(leftWall.WaveRoutine(cancellationToken));
            Routine.Run(rightWall.WaveRoutine(cancellationToken));

            yield return Routine.WaitForAll(
                Routine.Run(leftWall.FadeInRoutine(cancellationToken)),
                Routine.Run(rightWall.FadeInRoutine(cancellationToken))
            );

            var shotsLeft = _bulletsPerWall;

            while (shotsLeft > 0) {
                for (int k = 0; k < _shotsBeforeLongDelay; k++) {
                    Routine.Run(leftWall.ShootRandomBulletRoutine(cancellationToken));
                    Routine.Run(rightWall.ShootRandomBulletRoutine(cancellationToken));

                    shotsLeft--;

                    if (shotsLeft == 0) {
                        break;
                    }

                    yield return Routine.WaitForSeconds(_shootDelayTimeSeconds);
                }

                yield return Routine.WaitForSeconds(_shootLongDelayTimeSeconds);
            }
        }

        private Wall SpawnLeftWall() {
            var topPoint = DodgeBox.RawPosition + (DodgeBox.Size.But(x: -DodgeBox.Size.x) / 2) - VerticalMargin - HorizontalOffset;
            var bottomPoint = DodgeBox.RawPosition - (DodgeBox.Size / 2) + VerticalMargin - HorizontalOffset;
            var step = 1f / (_bulletsPerWall - 1);

            var bullets = new List<Bullet>();

            for (int i = 0; i < _bulletsPerWall; i++) {
                var position = Vector2.Lerp(topPoint, bottomPoint, step * i);
                var rotation = Quaternion.Euler(0f, 0f, -90f);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                bullets.Add(bullet);
            }

            return new Wall(bullets, topPoint.x, 1) {
                WaveIntensity = _wallWaveIntensity,
                WaveDensity = _wallWaveDensity,
                WaveSpeed = _wallWaveSpeed,
                BulletMaxSpeed = _bulletMaxSpeed,
                BulletAccelerationTimeSeconds = _bulletAccelerationTimeSeconds,
                BulletLifeTime = _bulletLifeTime
            };
        }

        private Wall SpawnRightWall() {
            var topPoint = DodgeBox.RawPosition + (DodgeBox.Size / 2) - VerticalMargin + HorizontalOffset;
            var bottomPoint = DodgeBox.RawPosition + (DodgeBox.Size.But(y: -DodgeBox.Size.y) / 2) + VerticalMargin + HorizontalOffset;
            var step = 1f / (_bulletsPerWall - 1);

            var bullets = new List<Bullet>();

            for (int i = 0; i < _bulletsPerWall; i++) {
                var position = Vector2.Lerp(topPoint, bottomPoint, step * i);
                var rotation = Quaternion.Euler(0f, 0f, 90f);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                bullets.Add(bullet);
            }

            return new Wall(bullets, topPoint.x, -1) {
                WaveIntensity = _wallWaveIntensity,
                WaveDensity = _wallWaveDensity,
                WaveSpeed = _wallWaveSpeed,
                BulletMaxSpeed = _bulletMaxSpeed,
                BulletAccelerationTimeSeconds = _bulletAccelerationTimeSeconds,
                BulletLifeTime = _bulletLifeTime
            };
        }

        private class Wall {
            public float WaveIntensity { get; set; }
            public float WaveDensity { get; set; }
            public float WaveSpeed { get; set; }

            public float HorizontalPosition { get; set; }
            public int ShootDirection { get; set; }
            public float BulletMaxSpeed { get; set; }
            public float BulletAccelerationTimeSeconds { get; set; }
            public float BulletLifeTime { get; set; }

            private readonly List<Bullet> _bullets;

            public Wall(List<Bullet> bullets, float horizontalPosition, int shootDirection) {
                Assert.IsNotNull(bullets, "Bullets list was null.");

                _bullets = bullets;

                HorizontalPosition = horizontalPosition;
                ShootDirection = shootDirection;
                WaveIntensity = 1f;
                WaveDensity = 1f;
                WaveSpeed = 1f;
            }

            public void Hide() {
                foreach (var bullet in _bullets) {
                    bullet.Alpha = 0f;
                }
            }

            public IEnumerator<Routine> ShootRandomBulletRoutine(CancellationToken cancellationToken) {
                var id = Random.Range(0, _bullets.Count);
                var bullet = _bullets[id];
                _bullets.RemoveAt(id);

                var elapsedTime = 0f;

                while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                    elapsedTime = BulletLifeTime > 0f
                        ? Mathf.Clamp01(elapsedTime + Time.deltaTime / BulletLifeTime)
                        : 1f;

                    var speedT = BulletAccelerationTimeSeconds > 0
                        ? elapsedTime / BulletAccelerationTimeSeconds
                        : 1f;

                    var speed = Mathf.Lerp(0f, BulletMaxSpeed, speedT);

                    bullet.RawPosition += new Vector2(ShootDirection * speed * Time.deltaTime, 0f);

                    yield return Routine.NextFrame();
                }

                yield return Routine.WaitForSubroutine(bullet.FadeOutRoutine(0.25f, cancellationToken));

                Destroy(bullet.gameObject);
            }

            public IEnumerator<Routine> FadeInRoutine(CancellationToken cancellationToken) {
                foreach(var bullet in _bullets) {
                    Routine.Run(bullet.FadeInRoutine(0.5f, cancellationToken));

                    yield return Routine.WaitForSeconds(0.1f);
                }
            }

            public IEnumerator<Routine> WaveRoutine(CancellationToken cancellationToken) {
                var elapsedTime = 0f;

                while (!cancellationToken.IsCancellationRequested) {
                    elapsedTime += Time.deltaTime * WaveSpeed;

                    for (int i = 0; i < _bullets.Count; i++) {
                        var bullet = _bullets[i];

                        var x = HorizontalPosition + Mathf.Sin(bullet.RawPosition.y * WaveDensity + elapsedTime) * WaveIntensity;

                        bullet.RawPosition = bullet.RawPosition.But(x: x);
                    }

                    yield return Routine.NextFrame();
                }
            }
        }
    }
}
