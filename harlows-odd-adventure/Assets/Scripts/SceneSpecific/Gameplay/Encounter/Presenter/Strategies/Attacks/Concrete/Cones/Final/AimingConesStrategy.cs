using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "final-aiming-cones", menuName = "Project/Encounters/Attack/Traffic Cones/FINAL/Aiming Cones", order = 5)]
    public class AimingConesStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Points")]
        [SerializeField, Min(0)]
        private float _radius;

        [SerializeField, Min(0)]
        private int _spawnpointsAmount;

        [Header("Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstBulletSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _spawnBulletDelaySeconds;

        [Header("Bullets Properties")]
        [SerializeField, Min(0f)]
        private float _bulletMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        private WeightsFairnessSystem weights;

        private List<Bullet> bullets;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();
            weights = new(_spawnpointsAmount, 0.5f);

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
            var idOffset = Random.Range(0, _spawnpointsAmount - 1);

            while (!cancellationToken.IsCancellationRequested) {
                var i = weights.GetRandomIdAndRecalculateWeights();

                var position = DodgeBox.RawPosition3D + Quaternion.Euler(0f, 0f, step * (i + idOffset)) * new Vector3(0f, _radius);
                var direction = Soul.RawPosition3D - position;

                var bullet = Instantiate(_bulletPrefab, position, new());
                bullet.transform.up = direction;
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                bullets.Add(bullet);

                yield return Routine.WaitForSeconds(_spawnBulletDelaySeconds, cancellationToken);
            }
        }

        protected IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken canellationToken) {
            var cameraBounds = Camera.main.GetBounds(Vector2.one);

            while (!canellationToken.IsCancellationRequested) {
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

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            var step = 360f / _spawnpointsAmount;

            for (int i = 0; i < _spawnpointsAmount; i++) {
                Gizmos.DrawCube(dodgeBox.transform.position + Quaternion.Euler(0f, 0f, step * i) * new Vector2(0f, _radius), new Vector3(0.25f, 0.25f));
            }
        }
    }
}
