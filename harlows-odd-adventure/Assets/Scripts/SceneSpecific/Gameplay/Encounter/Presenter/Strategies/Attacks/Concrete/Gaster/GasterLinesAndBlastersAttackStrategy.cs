using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-lines-and-blasters", menuName = "Project/Encounters/Attack/Gaster/Lines and Blasters")]
    public class GasterLinesAndBlastersAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private GasterBlaster _gasterBlasterPrefab;

        [Header("Spawn Points")]
        [SerializeField, Min(0f)]
        private float _linePairsVerticalSpawnDistance;

        [SerializeField, Min(0f)]
        private float _linesVerticalSpawnOffset;

        [SerializeField, Min(0f)]
        private float _conesHorizontalSpawnDistance;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstBulletSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _bulletSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _firstGasterBlasterSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _gasterBlasterSpawnDelaySeconds;

        [Header("Bullet Properties")]
        [SerializeField, Min(0f)]
        private float _bulletMovementSpeed;

        [SerializeField, Min(0f)]
        private float _conesHorizontalFullAlphaDistance;

        [Header("Gaster Blasters")]
        [SerializeField]
        private GasterBlaster.Config[] _topGasterBlasterConfigs;

        [SerializeField]
        private GasterBlaster.Config[] _middleGasterBlasterConfigs;

        [SerializeField]
        private GasterBlaster.Config[] _bottomGasterBlasterConfigs;

        [Header("Fairness")]
        [SerializeField]
        private float _weightsCost;

        [SerializeField, Min(0f)]
        private float _gasterBlasersShootDelaySeconds;

        private List<Bullet> bullets; 

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();

            yield return Routine.WaitForAll(
                SpawnBlastersRoutine(cancellationToken),
                SpawnBulletsRoutine(cancellationToken),
                HandleBulletsRoutine(cancellationToken)
            );

            bullets.ClearAndDestroyMonoBehaviourGameObjects();
        }

        private IEnumerator<Routine> SpawnBlastersRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstGasterBlasterSpawnDelaySeconds, cancellationToken);

            var gasterBlasterConfigs = new GasterBlaster.Config[][] {
                _topGasterBlasterConfigs,
                _middleGasterBlasterConfigs,
                _bottomGasterBlasterConfigs
            };

            var rowsWeights = new WeightsFairnessSystem(3, _weightsCost);
            
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < 2 && !cancellationToken.IsCancellationRequested; i++) {
                    var rowId = rowsWeights.GetRandomIdAndRecalculateWeights();
                    var config = gasterBlasterConfigs[rowId][i].CopyWithOffset(DodgeBox.RoundPosition);

                    var blaster = Instantiate(_gasterBlasterPrefab, config.SpawnPosition, new());
                    blaster.SetLocalScale(2);
                    blaster.Initialize(AudioPlayer);

                    Routine.Run(blaster.PerformRoutine(config, _gasterBlasersShootDelaySeconds, cancellationToken));
                    
                    yield return Routine.WaitForSeconds(_gasterBlasterSpawnDelaySeconds, cancellationToken);
                }
            }
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBulletSpawnDelaySeconds, cancellationToken);

            var verticalSign = RandomEx.Sign;
            var horizontalSign = RandomEx.Sign;

            yield return Routine.WaitForAll(
                SpawnLinePairsRoutine(DodgeBox.RawPosition.y + _linePairsVerticalSpawnDistance, verticalSign, horizontalSign, cancellationToken),
                SpawnLinePairsRoutine(DodgeBox.RawPosition.y - _linePairsVerticalSpawnDistance, verticalSign, horizontalSign, cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnLinePairsRoutine(float verticalPosition, float verticalSign, float horizontalSign, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                var position = new Vector2(DodgeBox.RawPosition.x + horizontalSign * _conesHorizontalSpawnDistance, verticalPosition + verticalSign * _linesVerticalSpawnOffset);
                var rotation = Quaternion.Euler(0f, 0f, horizontalSign * 90f);

                SpawnBullet(position, rotation);

                position = new Vector2(DodgeBox.RawPosition.x - horizontalSign * _conesHorizontalSpawnDistance, verticalPosition - verticalSign * _linesVerticalSpawnOffset);
                rotation = Quaternion.Euler(0f, 0f, -horizontalSign * 90f);

                SpawnBullet(position, rotation);

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private void SpawnBullet(Vector2 position, Quaternion rotation) {
            var bullet = Instantiate(_bulletPrefab, position, rotation);
            bullet.SetLocalScale(2);

            bullets.Add(bullet);
        }

        private IEnumerator<Routine> HandleBulletsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += Time.deltaTime * _bulletMovementSpeed * bullet.transform.up;

                    var distance = Mathf.Abs(DodgeBox.RawPosition.x - bullet.RawPosition.x);

                    var alpha = distance > _conesHorizontalFullAlphaDistance
                        ? Mathf.Clamp01(Mathf.InverseLerp(_conesHorizontalSpawnDistance, _conesHorizontalFullAlphaDistance, distance))
                        : 1f;

                    bullet.Alpha = alpha;
                }
                
                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(_conesHorizontalSpawnDistance, _linePairsVerticalSpawnDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(_conesHorizontalSpawnDistance, -_linePairsVerticalSpawnDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(-_conesHorizontalSpawnDistance, _linePairsVerticalSpawnDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(-_conesHorizontalSpawnDistance, -_linePairsVerticalSpawnDistance));

            foreach (var config in _topGasterBlasterConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }

            foreach (var config in _middleGasterBlasterConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }

            foreach (var config in _bottomGasterBlasterConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }
        }
    }
}
