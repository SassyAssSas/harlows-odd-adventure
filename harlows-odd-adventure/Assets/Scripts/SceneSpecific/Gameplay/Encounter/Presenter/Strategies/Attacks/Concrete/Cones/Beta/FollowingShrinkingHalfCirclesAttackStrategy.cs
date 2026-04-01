using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "beta-following-shrinking-halfcircles", menuName = "Project/Encounters/Attack/Traffic Cones/BETA/Following Shrinking Half-Circles")]
    public class FollowingShrinkingHalfCirclesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private int _circlesAmount;

        [Header("Spawn Delays")]
        [SerializeField]
        private float _firstSpawnDelay;

        [SerializeField]
        private float _spawnDelay;

        [Header("Circle Properties")]
        [SerializeField]
        private float _spawnRadius;

        [SerializeField]
        private float _shrinkTimeSeconds;

        [SerializeField]
        private float _bulletsPerBatch;

        [SerializeField]
        private float _bulletsAngleDistance;

        [Header("Visuals")]
        [SerializeField, Min(0.001f)]
        private float _bulletFadeInTimeSeconds;

        [Header("Fairness")]
        [SerializeField, Min(0.001f)]
        private float _bulletMainTensionPoints;

        private WeightsFairnessSystem weights;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            weights = new(4, 1f);

            yield return Routine.WaitForSubroutine(SpawnCirclesRoutine(cancellationToken) );
        }

        private IEnumerator<Routine> SpawnCirclesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSpawnDelay, cancellationToken);

            for (int i = 0; i < _circlesAmount && !cancellationToken.IsCancellationRequested; i++) {
                var offset = weights.GetRandomIdAndRecalculateWeights() * 90f + Random.Range(45f, 45f);
                var bullets = new List<Bullet>();

                var center = Vector2.Distance(DodgeBox.RawPosition, Soul.RawPosition) <= 0.5f
                    ? Soul.RawPosition
                    : DodgeBox.RawPosition + (Soul.RawPosition - DodgeBox.RawPosition).normalized * 0.5f;

                for (int j = 0; j < _bulletsPerBatch; j++) {
                    var angle = offset + _bulletsAngleDistance * j;
                    var position = center + (Vector2)(Quaternion.Euler(0f, 0f, angle) * new Vector3(0f, _spawnRadius));

                    var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, angle + 180f));
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                    bullet.TensionPoints = _bulletMainTensionPoints;

                    Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                    bullets.Add(bullet);
                }

                var circle = new Circle(bullets, center, _spawnRadius, offset);

                Routine.Run(HandleCircleMovementRoutine(circle, cancellationToken));

                yield return Routine.WaitForSeconds(_spawnDelay, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleCircleMovementRoutine(Circle circle, CancellationToken cancellationToken) {
            var lastSoulPosition = Soul.RawPosition;

            yield return Routine.DoOverTime(_shrinkTimeSeconds, cancellationToken, (t) => {
                circle.Radius = Mathf.Lerp(_spawnRadius, 0f, t);

                for (int i = 0; i < circle.Bullets.Count; i++) {
                    var bullet = circle.Bullets[i];
                    
                    var soulPositionDelta = Soul.RawPosition - lastSoulPosition;
                    circle.Center += soulPositionDelta * Easing.InExpo(1f - t);
                    
                    var angle = circle.Angle + _bulletsAngleDistance * i;

                    bullet.RawPosition = circle.Center + (Vector2)(Quaternion.Euler(0f, 0f, angle) * new Vector3(0f, circle.Radius));

                    lastSoulPosition = Soul.RawPosition;
                }
            });

            circle.Destroy();
        }

        private class Circle {
            public List<Bullet> Bullets { get; }
            public Vector2 Center { get; set; }
            public float Radius { get; set; }
            public float Angle { get; set; }

            public Circle(List<Bullet> bullets, Vector2 center, float radius, float angle) {
                Bullets = bullets;
                Center = center;
                Radius = radius;
                Angle = angle;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    Object.Destroy(bullet.gameObject);
                }
            }
        }
    }
}
