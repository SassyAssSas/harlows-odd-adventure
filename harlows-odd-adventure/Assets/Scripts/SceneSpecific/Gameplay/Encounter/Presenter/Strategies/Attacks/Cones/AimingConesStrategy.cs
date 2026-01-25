using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "aiming-cones", menuName = "Project/Attacks/Cone/Aiming Cones")]
    public class AimingConesStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField, Min(0)]
        private float _radius;

        [SerializeField, Min(0)]
        private int _spawnpointsAmount;

        [SerializeField, Min(0.001f)]
        private float _spawnBulletDelaySeconds;

        [SerializeField, Min(0f)]
        private float _bulletMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        [SerializeField]
        private float _firstBulletSpawnDelaySeconds;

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

        protected IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBulletSpawnDelaySeconds, cancellationToken);

            var step = 360f / _spawnpointsAmount;

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < _spawnpointsAmount; i++) {
                    var position = DodgeBox.RawPosition3D + Quaternion.Euler(0f, 0f, step * i) * new Vector3(0f, _radius);
                    var direction = Soul.RawPosition3D - position;

                    var bullet = Instantiate(_bulletPrefab, position, new());
                    bullet.transform.up = direction;
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                    Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                    bullets.Add(bullet);

                    yield return Routine.WaitForSeconds(_spawnBulletDelaySeconds, cancellationToken);

                    if (cancellationToken.IsCancellationRequested) {
                        break;
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        protected IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken canellationToken) {
            while (!canellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    bullets[i].RawPosition3D += Time.deltaTime * _bulletMovementSpeed * bullets[i].transform.up;
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            var step = 360f / _spawnpointsAmount;

            for (int i = 0; i < _spawnpointsAmount; i++) {
                Gizmos.DrawCube(dodgeBox.transform.position + Quaternion.Euler(0f, 0f, step * i) * new Vector2(0f, _radius), new Vector3(0.25f, 0.25f));
            }
        }
    }
}
