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

        [Header("Fairness")]
        [SerializeField, Min(0f)]
        private int _columnsAmount;

        [SerializeField, Min(0f)]
        private float _columnWeightCost;

        private List<Star> stars;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            stars = new();

            yield return Routine.WaitForSubroutine(SpawnBulletsRoutine(cancellationToken));

            stars.ClearAndDispose();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstStarSpawnDelay, cancellationToken);

            var weights = new WeightsFairnessSystem(_columnsAmount, _columnWeightCost);

            while (!cancellationToken.IsCancellationRequested) {
                var bullets = new List<Bullet>();

                var columnId = weights.GetRandomIdAndRecalculateWeights();
                var starPosition = RandomEx.GetPositionWithinBoundsColumns(DodgeBox.RawPosition + _spawnAreaDistance, _spawnAreaSize, _columnsAmount, columnId);

                for (int i = 0; i < _conesPerStar; i++) {
                    
                }

                
                yield return Routine.WaitForSeconds(_starSpawnDelay, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleStarRoutine(Star star, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();
            }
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
            public float Radius { get; set; }

            public Star(List<Bullet> bullets, Vector2 position, float radius) {
                Bullets = bullets;
                Position = position;
                Radius = radius;
            }

            public void Dispose() {
                Bullets.ClearAndDestroyMonoBehaviourGameObjects();
            }
        }
    }
}
