using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "omega-spears", menuName = "Project/Encounters/Attack/Traffic Cones/OMEGA/Spears", order = 4)]
    public class SpearsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spears Spawn Areas")]
        [SerializeField]
        private Vector2 _spawnAreaSize;

        [SerializeField, Min(0f)]
        private float _spawnAreaHorizontalDistance;

        [Header("Spears Spawn Delay")]
        [SerializeField, Min(0.001f)]
        private float _firstSpearSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _spearSpawnDelaySeconds;

        [Header("Spears Properties")]
        [SerializeField, Min(0)]
        private int _bulletsPerSpear;

        [SerializeField, Min(0f)]
        private float _spearLastBulletSpeed;

        [SerializeField, Min(0f)]
        private float _spearFirstBulletSpeed;

        [SerializeField, Min(0f)]
        private float _spearBulletSpeedAcceleration;

        [Header("Spear Batches")]
        [SerializeField, Min(1)]
        private int _spearsPerBatch;

        [SerializeField, Min(0f)]
        private float _batchSpreadAngle;

        [Header("Falling Bullets Spawn Area")]
        [SerializeField]
        private float _fallingBulletsSpawnAreaVerticalDistance;

        [SerializeField]
        private float _fallingBulletsSpawnAreaHeight;

        [Header("Falling Bullets Spawn Delay")]
        [SerializeField]
        private float _fallingBulletFirstSpawnDelaySeconds;

        [SerializeField]
        private float _fallingBulletSpawnDelaySeconds;

        [Header("Falling Bullets Properties")]
        [SerializeField, Min(0f)]
        private float _fallingBulletInitialSpeed;

        [SerializeField, Min(0f)]
        private float _fallingBulletMaxSpeed;

        [SerializeField, Min(0f)]
        private float _fallingBulletSpeedAcceleration;

        [Header("Visuals")]
        [SerializeField]
        private float _spearLastBulletFadeInTimeSeconds;

        [SerializeField]
        private float _spearFirstBulletFadeInTimeSeconds;

        [SerializeField]
        private float _fallingBulletFadeInTimeSeconds;

        private List<Spear> spears;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            spears = new();
            
            yield return Routine.WaitForAll(
                SpawnSpearsRoutine(cancellationToken),
                HandleSpearsMovementRoutine(cancellationToken)
            );

            foreach (var spear in spears) {
                spear.Destroy();
            }

            spears.Clear();
        }

        private IEnumerator<Routine> SpawnSpearsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSpearSpawnDelaySeconds, cancellationToken);

            var spawnAreas = new Bounds[] {
                new(DodgeBox.RawPosition + new Vector2(_spawnAreaHorizontalDistance, 0f), _spawnAreaSize),
                new(DodgeBox.RawPosition + new Vector2(-_spawnAreaHorizontalDistance, 0f), _spawnAreaSize),
            };

            var angleStep = _spearsPerBatch != 1
                ? _batchSpreadAngle / (_spearsPerBatch - 1)
                : 0f;

            var halfSpreadAngle = _batchSpreadAngle / 2;

            while (!cancellationToken.IsCancellationRequested) {
                foreach (var area in spawnAreas) {
                    var position = area.RandomPosition();

                    for (int i = 0; i < _spearsPerBatch; i++) {
                        var bullets = new List<BulletMetadata>();

                        var direction = Quaternion.Euler(0f, 0f, -halfSpreadAngle + angleStep * i) * (Soul.RawPosition - position);

                        for (int j = 0; j < _bulletsPerSpear; j++) {
                            var bullet = Instantiate(_bulletPrefab, position, new());
                            bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                            bullet.transform.up = direction;

                            var fadeInTimeSeconds = Mathf.Lerp(_spearLastBulletFadeInTimeSeconds, _spearFirstBulletFadeInTimeSeconds, 1f / _bulletsPerSpear * j);

                            Routine.Run(bullet.FadeInRoutine(fadeInTimeSeconds, cancellationToken));

                            bullets.Add(new BulletMetadata(bullet));
                        }

                        spears.Add(new Spear(bullets, direction));
                    }
                }

                yield return Routine.WaitForSeconds(_spearSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleSpearsMovementRoutine(CancellationToken cancellationToken) {
            var step = 1f / _bulletsPerSpear;

            while (!cancellationToken.IsCancellationRequested) {
                foreach (var spear in spears) {
                    for (int i = 0; i < spear.Bullets.Count; i++) {
                        var metadata = spear.Bullets[i];
                        var targetSpeed = Mathf.Lerp(_spearLastBulletSpeed, _spearFirstBulletSpeed, step * i);

                        metadata.Speed += Time.deltaTime * _spearBulletSpeedAcceleration;
                        if (metadata.Speed > targetSpeed) {
                            metadata.Speed = targetSpeed;
                        }

                        metadata.Bullet.RawPosition += Time.deltaTime * metadata.Speed * spear.Direction;
                    }
                }
                
                yield return Routine.NextFrame();
            }   
        }

        private IEnumerator<Routine> SpawnAimedBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_fallingBulletFirstSpawnDelaySeconds, cancellationToken);

            var minY = DodgeBox.RawPosition.y + _fallingBulletsSpawnAreaVerticalDistance + _fallingBulletsSpawnAreaHeight / 2f;
            var maxY = DodgeBox.RawPosition.y + _fallingBulletsSpawnAreaVerticalDistance - _fallingBulletsSpawnAreaHeight / 2f;

            while (!cancellationToken.IsCancellationRequested) {
                var position = new Vector2(Soul.RawPosition.x, Random.Range(minY, maxY));
                var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, 180f));
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                bullet.Alpha = 0f;

                Routine.Run(HandleFallingBulletRoutine(bullet, cancellationToken));
                
                yield return Routine.WaitForSeconds(_fallingBulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleFallingBulletRoutine(Bullet bullet, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(bullet.FadeInRoutine(_fallingBulletFadeInTimeSeconds, cancellationToken));

            var speed = _fallingBulletInitialSpeed;

            while (!cancellationToken.IsCancellationRequested) {
                speed += Time.deltaTime * _fallingBulletSpeedAcceleration;
                if (speed > _fallingBulletMaxSpeed) {
                    speed = _fallingBulletMaxSpeed;
                }

                bullet.RawPosition += Time.deltaTime * new Vector2(0f, -speed);

                yield return Routine.NextFrame();
            }

            Destroy(bullet.gameObject);
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_spawnAreaHorizontalDistance, 0f), _spawnAreaSize);
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_spawnAreaHorizontalDistance, 0f), _spawnAreaSize);

            var minX = dodgeBox.transform.position.x - BoxSize.x / 2f;
            var maxX = dodgeBox.transform.position.x + BoxSize.x / 2f;

            var minY = dodgeBox.transform.position.y + _fallingBulletsSpawnAreaVerticalDistance + _fallingBulletsSpawnAreaHeight / 2f;
            var maxY = dodgeBox.transform.position.y + _fallingBulletsSpawnAreaVerticalDistance - _fallingBulletsSpawnAreaHeight / 2f;

            Gizmos.DrawLine(new Vector3(minX, maxY), new Vector3(maxX, maxY));
            Gizmos.DrawLine(new Vector3(minX, minY), new Vector3(maxX, minY));
        }

        private class Spear {
            public List<BulletMetadata> Bullets { get; }
            public Vector2 Direction { get; }

            public Spear(List<BulletMetadata> bullets, Vector2 direction) {
                Bullets = bullets;
                Direction = direction;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    bullet.Destroy();
                }
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; }
            public float Speed { get; set; }

            public BulletMetadata(Bullet bullet, float speed = 0) {
                Bullet = bullet;
                Speed = speed;
            }

            public void Destroy() {
                Object.Destroy(Bullet.gameObject);
            }
        }
    }
}
