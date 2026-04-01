using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "omega-stars", menuName = "Project/Encounters/Attack/Traffic Cones/OMEGA/Stars", order = 4)]
    public class OmegaStarsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Area")]
        [SerializeField]
        private Vector2 _spawnAreaDistance;

        [SerializeField, Min(0f)]
        private Vector2 _spawnAreaSize;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstStarSpawnDelay;

        [SerializeField, Min(0f)]
        private float _starSpawnDelay;

        [Header("Stars Properties")]
        [SerializeField]
        private Vector2 _starsMovementDistance;

        [SerializeField, Min(0f)]
        private float _starsMovementTimeSeconds;

        [SerializeField, Min(0f)]
        private float _starRadius;

        [SerializeField, Min(0)]
        private int _conesPerStar;

        [SerializeField, Min(0f)]
        private float _starMinRotationSpeed;

        [SerializeField, Min(0f)]
        private float _starMaxRotationSpeed;

        [Header("Fairness")]
        [SerializeField, Min(0f)]
        private int _columnsAmount;

        [SerializeField, Min(0f)]
        private float _columnWeightCost;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _starFadeInTimeSeconds;

        private List<Star> stars;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            stars = new();

            yield return Routine.WaitForSubroutine(SpawnBulletsRoutine(cancellationToken));

            stars.ClearAndDispose();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstStarSpawnDelay, cancellationToken);

            var weights = new WeightsFairnessSystem(_columnsAmount, _columnWeightCost);

            var angleStep = 360f / _conesPerStar;

            while (!cancellationToken.IsCancellationRequested) {
                var bullets = new List<Bullet>();

                var angleOffset = RandomEx.Angle;
                var columnId = weights.GetRandomIdAndRecalculateWeights();
                var starPosition = RandomEx.GetPositionWithinBoundsColumns(DodgeBox.RawPosition + _spawnAreaDistance, _spawnAreaSize, _columnsAmount, columnId);

                for (int i = 0; i < _conesPerStar; i++) {
                    var rotation = Quaternion.Euler(0f, 0f, angleOffset + angleStep * i);
                    var position = (Vector3)starPosition + rotation * new Vector3(0f, _starRadius);

                    var bullet = Instantiate(_bulletPrefab, position, rotation);
                    bullet.SetLocalScale(2f);

                    bullets.Add(bullet);
                }

                var star = new Star(bullets, starPosition, _starRadius, angleOffset);

                Routine.Run(HandleStarRoutine(star, cancellationToken));

                yield return Routine.WaitForSeconds(_starSpawnDelay, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleStarRoutine(Star star, CancellationToken cancellationToken) {
            var angleStep = 360f / _conesPerStar;
            var rotationSpeed = Random.Range(_starMinRotationSpeed, _starMaxRotationSpeed);

            var startPosition = star.Position;
            var targetPosition = startPosition + _starsMovementDistance;

            Routine.Run(StarFadeInRoutine(star, cancellationToken));

            yield return Routine.DoOverTime(_starsMovementTimeSeconds, cancellationToken, (t) => {
                for (int i = 0; i < star.Bullets.Count; i++) {
                    var bullet = star.Bullets[i];

                    star.Angle += Time.deltaTime * rotationSpeed;
                    star.Position = Vector2.Lerp(startPosition, targetPosition, t);

                    var rotation = Quaternion.Euler(0f, 0f, star.Angle + angleStep * i);
                    var position = (Vector3)star.Position + rotation * new Vector3(0f, _starRadius);

                    bullet.SetRawPositionAndRotation(position, rotation);
                }
            });
        }

        private IEnumerator<Routine> StarFadeInRoutine(Star star, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_starFadeInTimeSeconds, cancellationToken, (t) => {
                foreach (var bullet in star.Bullets) {
                    bullet.Alpha = Easing.OutSine(t);
                }
            });
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var position = dodgeBox.transform.position + (Vector3)_spawnAreaDistance;

            GizmosEx.DrawWireCubeWithColumns(position, _spawnAreaSize, _columnsAmount);

            Gizmos.color = new Color(1f, 0f, 0f, 0.2f);
            Gizmos.DrawWireCube(position + (Vector3)_starsMovementDistance, _spawnAreaSize);
        }

        private class Star : System.IDisposable {
            public List<Bullet> Bullets { get; }

            public Vector2 Position { get; set; }
            public float Angle { get; set; }
            public float Radius { get; set; }

            public Star(List<Bullet> bullets, Vector2 position, float radius, float angle) {
                Bullets = bullets;
                Position = position;
                Radius = radius;
                Angle = angle;
            }

            public void Dispose() {
                Bullets.ClearAndDestroyMonoBehaviourGameObjects();
            }
        }
    }
}
