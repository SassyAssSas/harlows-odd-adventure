using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "omega-triplets", menuName = "Project/Encounters/Attack/Traffic Cones/OMEGA/Triplets", order = 4)]
    public class TripletsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnAreasHorizontalDistance;

        [SerializeField, Min(0f)]
        private Vector2 _spawnAreasSize;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstBatchSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _batchSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _layerSpawnDelaySeconds;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBullet;

        [SerializeField, Min(2)]
        private int _rowsAmount;

        [SerializeField, Min(0f)]
        private float _rowsWeightsCost;

        [Header("Batch Properties")]
        [SerializeField, Min(1)]
        private int _layersPerBatch;
        
        [SerializeField, Min(0f)]
        private float _bulletAngleOffset;

        [Header("Bullets Properties")]
        [SerializeField, Min(0f)]
        private float _bulletMovementSpeed;
        
        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        private List<Bullet> bullets;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();

            yield return Routine.WaitForAll(
                SpawnBulletsRoutine(cancellationToken),
                HandleBulletsRoutine(cancellationToken)
            );

            bullets.ClearAndDestroyMonoBehaviourGameObjects();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBatchSpawnDelaySeconds, cancellationToken);

            var sign = RandomEx.Sign;
            var weights = new WeightsFairnessSystem(_rowsAmount, _rowsWeightsCost);

            while (!cancellationToken.IsCancellationRequested) {
                var rowId = weights.GetRandomIdAndRecalculateWeights();
                var position = RandomEx.GetPositionWithinBoundsRows(DodgeBox.RawPosition + new Vector2(sign * _spawnAreasHorizontalDistance, 0f), _spawnAreasSize, _rowsAmount, rowId);

                Routine.Run(SpawnBatchRoutine(position, cancellationToken));

                sign = -sign;

                yield return Routine.WaitForSeconds(_batchSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnBatchRoutine(Vector2 position, CancellationToken cancellationToken) {
            for (int i = 0; i < _layersPerBatch && !cancellationToken.IsCancellationRequested; i++) {
                var direction = Soul.RawPosition - position;

                SpawnBullet(position, direction, cancellationToken);
                SpawnBullet(position, Quaternion.Euler(0f, 0f, _bulletAngleOffset) * direction, cancellationToken);
                SpawnBullet(position, Quaternion.Euler(0f, 0f, -_bulletAngleOffset) * direction, cancellationToken);

                yield return Routine.WaitForSeconds(_layerSpawnDelaySeconds, cancellationToken);
            }
        }

        private void SpawnBullet(Vector2 position, Vector2 direction, CancellationToken cancellationToken) {
            var bullet = Instantiate(_bulletPrefab, position, new());
            bullet.transform.up = direction;
            bullet.SetLocalScale(2f);
            bullet.TensionPoints = _tensionPointsPerBullet;

            Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

            bullets.Add(bullet);
        }

        private IEnumerator<Routine> HandleBulletsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var bullet in bullets) {
                    bullet.RawPosition3D += Time.deltaTime * _bulletMovementSpeed * bullet.transform.up;
                }
                
                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_spawnAreasHorizontalDistance, 0f), _spawnAreasSize);
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_spawnAreasHorizontalDistance, 0f), _spawnAreasSize);
        }
    }
}
