using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "final-fireworks", menuName = "Project/Encounters/Attack/Traffic Cones/FINAL/Fireworks", order = 5)]
    public class FireworksAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private float _spawnBias;

        [SerializeField]
        private int _bulletsPerRow = 3;

        [SerializeField]
        private int _bulletsPerColumn = 4;

        [Header("Delay")]
        [SerializeField]
        private float _minFireworkSpawnDelaySeconds;

        [SerializeField]
        private float _maxFireworkSpawnDelaySeconds;

        [Header("Velocity")]
        [SerializeField]
        private Vector2 _minSpawnVelocity;

        [SerializeField]
        private Vector2 _maxSpawnVelocity;

        [SerializeField]
        private float _velocityBias;

        [SerializeField, Min(0f)]
        private float _maxFallSpeed;

        [SerializeField]
        private float _gravity;

        private List<BulletVelocityPair> pairs = new();

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                Routine.Run(SpawnFireworksRoutine(cancellationToken)),
                Routine.Run(MoveBulletsRoutine(cancellationToken))
            );

            foreach (var pair in pairs) {
                Destroy(pair.Bullet.gameObject);
            }

            pairs.Clear();
        }

        private IEnumerator<Routine> SpawnFireworksRoutine(CancellationToken cancellationToken) {
            var rightSide = Random.Range(0, 2) == 0;
            var tStep = 1f / _bulletsPerRow;

            var velocities = new Vector2[_bulletsPerRow, _bulletsPerColumn];

            for (int i = 0; i < _bulletsPerRow; i++) {
                var x = Mathf.Lerp(_minSpawnVelocity.x, _maxSpawnVelocity.x, tStep * i);

                for (int j = 0; j < _bulletsPerColumn; j++) {
                    var y = Mathf.Lerp(_minSpawnVelocity.y, _maxSpawnVelocity.y, tStep * j);

                    velocities[i, j] = new Vector2(x, y);
                }
            }

            while (!cancellationToken.IsCancellationRequested) {
                var spawnBias = new Vector2(Random.Range(-_spawnBias, _spawnBias), Random.Range(-_spawnBias, _spawnBias));

                var spawnPosition = rightSide
                    ? DodgeBox.RoundPosition + new Vector2(3f, -1f) + spawnBias
                    : DodgeBox.RoundPosition + new Vector2(-3f, -1f) + spawnBias;

                for (int i = 0; i < _bulletsPerRow; i++) {
                    for (int j = 0; j < _bulletsPerColumn; j++) {
                        var bullet = Instantiate(_bulletPrefab, spawnPosition, new());
                        if (Random.Range(0, 4) != 3) {
                            bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                        }

                        var velocityBias = new Vector2(Random.Range(-_velocityBias, _velocityBias), Random.Range(-_velocityBias, _velocityBias));

                        var velocity = velocities[i, j] + velocityBias;

                        if (rightSide) {
                            velocity.x = -velocity.x;
                        }

                        pairs.Add(new(bullet, velocity));
                    }
                }

                rightSide = !rightSide;

                yield return Routine.WaitForSeconds(Random.Range(_minFireworkSpawnDelaySeconds, _maxFireworkSpawnDelaySeconds), cancellationToken);
            }
        }

        private IEnumerator<Routine> MoveBulletsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = pairs.Count - 1; i >= 0; i--) {
                    var pair = pairs[i];

                    pair.Bullet.RawPosition += pair.Velocity * Time.deltaTime;
                    pair.Bullet.transform.up = pair.Velocity;
                    pair.Velocity += new Vector2(0f, _gravity) * Time.deltaTime;

                    if (pair.Velocity.y < -_maxFallSpeed) {
                        pair.Velocity = pair.Velocity.But(y: -_maxFallSpeed);
                    }

                    if (pair.Bullet.RawPosition.y < -7f) {
                        Destroy(pair.Bullet.gameObject);
                        pairs.RemoveAt(i);
                    }
                }

                yield return Routine.NextFrame();
            }
        }
        
        private class BulletVelocityPair {
            public Bullet Bullet { get; }
            public Vector2 Velocity { get; set; }

            public BulletVelocityPair(Bullet bullet, Vector2 velocity) {
                Bullet = bullet;
                Velocity = velocity;
            }
        }
    }
}
