using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "rain-attack-strategy", menuName = "Project/Attacks/Rain")]
    public class RainAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField, Min(1)]
        private int _bigConeFrequency;

        [SerializeField, Min(1)]
        private int _conesPerSecond;

        [SerializeField]
        private float _maxHorizontalVelocity;

        [SerializeField]
        private float _spawnMaxHorizontalOffset;

        [SerializeField, Min(1)]
        private float _acceleration;

        [SerializeField]
        private float _attackTimeSeconds = 8f;

        [SerializeField]
        private float _maxFallSpeed;

        private List<BulletMetadata> bulletsMetadata = new();
        private float previousHorizontalOffset;

        public override IEnumerator<Routine> PerformAttackRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default) {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(PerformAttackInternalRoutine(dodgeBox, soul, cts.Token));

            yield return Routine.WaitForSeconds(_attackTimeSeconds);

            cts.Cancel();
            cts.Dispose();
        }

        private IEnumerator<Routine> PerformAttackInternalRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default) {
            yield return Routine.WaitForAll(
                Routine.Run(MoveConesRoutine(cancellationToken)),
                Routine.Run(SpawnConesRoutine(dodgeBox, cancellationToken))
            );

            foreach (var metadata in bulletsMetadata) {
                Destroy(metadata.Bullet.gameObject);
            }

            bulletsMetadata.Clear();
        }

        private IEnumerator<Routine> SpawnConesRoutine(DodgeBox dodgeBox, CancellationToken cancellationToken = default) {
            var delay = 1f / _conesPerSecond;
            var iteration = 0;

            while (!cancellationToken.IsCancellationRequested) {
                var horizontalOffset = Random.Range(-_spawnMaxHorizontalOffset, _spawnMaxHorizontalOffset);
                    
                if (Mathf.Abs(horizontalOffset - previousHorizontalOffset) < 0.5f) {
                    horizontalOffset *= -1f;
                }

                previousHorizontalOffset = horizontalOffset;

                var spawnPosition = dodgeBox.RawPosition + new Vector2(horizontalOffset, 2f);

                var bullet = Instantiate(_bulletPrefab, spawnPosition, Quaternion.Euler(0f, 0f, -180f));

                if (iteration % _bigConeFrequency == 0) {
                    bullet.transform.localScale = new Vector2(2, 2);
                }

                var velocity = new Vector2(Random.Range(-_maxHorizontalVelocity, _maxHorizontalVelocity), 0f);
                var metadata = new BulletMetadata(bullet, velocity);

                bulletsMetadata.Add(metadata);

                iteration++;

                yield return Routine.WaitForSeconds(delay, cancellationToken);
            }
        }

        private IEnumerator<Routine> MoveConesRoutine(CancellationToken cancellationToken = default) {
            var targetVelocity = _maxFallSpeed * Vector2.down;

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < bulletsMetadata.Count; i++) {
                    var metadata = bulletsMetadata[i];
                    var bullet = metadata.Bullet;
                    
                    bullet.RawPosition += metadata.Velocity * Time.deltaTime;

                    if (bullet.RawPosition.y < -7.5f) {
                        bulletsMetadata.Remove(metadata);
                        Destroy(metadata.Bullet.gameObject); 
                        continue;
                    }

                    metadata.Velocity = Vector2.MoveTowards(metadata.Velocity, targetVelocity, Time.deltaTime * _acceleration);
                }

                yield return Routine.NextFrame();
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; private set; }
            public Vector2 Velocity { get; set; }

            public BulletMetadata(Bullet bullet, Vector2 velocity) {
                Bullet = bullet;
                Velocity = velocity;
            }
        }
    }
}
