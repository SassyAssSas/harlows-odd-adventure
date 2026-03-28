using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-vertical-lines-and-blasters", menuName = "Project/Encounters/Attack/Gaster/Vertical Lines and Blasters")]
    public class GasterVerticalLinesAndBlastersAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private GasterBlaster _gasterBlasterPrefab;

        [Header("Spawn Points")]
        [SerializeField, Min(0f)]
        private float _bulletVerticalSpawnPointDistance;

        [SerializeField, Min(0f)]
        private float _bulletHorizontalSpawnPointDistance;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstBulletSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _bulletSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _firstGasterBlasterSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _gasterBlasterSpawnDelaySeconds;

        [Header("Bullets Properties")]
        [SerializeField, Min(0f)]
        private float _bulletMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletFullAlphaDistance;

        [Header("Gaster Blasters")]
        [SerializeField, Min(0f)]
        private float _gasterBlasterShootDelaySeconds;

        [SerializeField]
        private GasterBlaster.Config[] _gasterBlasterConfigs;

        private List<Bullet> bullets;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();

            yield return Routine.WaitForAll(
                SpawnGasterBlastersRoutine(cancellationToken),
                SpawnBulletsRoutine(cancellationToken)
                ,HandleBulletsRoutine(cancellationToken)
            );

            bullets.ClearAndDestroyMonoBehaviourGameObjects();
        }

        private IEnumerator<Routine> SpawnGasterBlastersRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstGasterBlasterSpawnDelaySeconds, cancellationToken);

            var weights = new WeightsFairnessSystem(_gasterBlasterConfigs.Length, 1f);

            while (!cancellationToken.IsCancellationRequested) {
                var config = _gasterBlasterConfigs[weights.GetRandomIdAndRecalculateWeights()].CopyWithOffset(DodgeBox.RoundPosition);

                var blaster = Instantiate(_gasterBlasterPrefab, config.SpawnPosition, new());
                blaster.SetLocalScale(2f);
                blaster.Initialize(AudioPlayer);

                Routine.Run(blaster.PerformRoutine(config, _gasterBlasterShootDelaySeconds, cancellationToken));

                yield return Routine.WaitForSeconds(_gasterBlasterSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBulletSpawnDelaySeconds, cancellationToken);

            var sign = RandomEx.Sign;
            var firstRotation = sign == 1f
                ? 180f
                : 0;

            var secondRotation = sign == 1f
                ? 0f
                : 180;

            while (!cancellationToken.IsCancellationRequested) {
                SpawnBullet(DodgeBox.RoundPosition + new Vector2(-_bulletHorizontalSpawnPointDistance, sign * _bulletVerticalSpawnPointDistance), firstRotation);

                SpawnBullet(DodgeBox.RoundPosition + new Vector2(0f, -sign * _bulletVerticalSpawnPointDistance), secondRotation);

                SpawnBullet(DodgeBox.RoundPosition + new Vector2(_bulletHorizontalSpawnPointDistance, sign * _bulletVerticalSpawnPointDistance), firstRotation);

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private void SpawnBullet(Vector2 position, float angle) {
            var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, angle));
            bullet.SetLocalScale(2f);

            bullets.Add(bullet);
        }

        private IEnumerator<Routine> HandleBulletsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += Time.deltaTime * _bulletMovementSpeed * bullet.transform.up;

                    var distance = Mathf.Abs(DodgeBox.RawPosition.y - bullet.RawPosition.y);

                    var alpha = distance > _bulletFullAlphaDistance
                        ? Mathf.Clamp01(Mathf.InverseLerp(_bulletVerticalSpawnPointDistance, _bulletFullAlphaDistance, distance))
                        : 1f;

                    bullet.Alpha = alpha;
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(0f, _bulletVerticalSpawnPointDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(0f, -_bulletVerticalSpawnPointDistance));

            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(_bulletHorizontalSpawnPointDistance, _bulletVerticalSpawnPointDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(_bulletHorizontalSpawnPointDistance, -_bulletVerticalSpawnPointDistance));

            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(-_bulletHorizontalSpawnPointDistance, _bulletVerticalSpawnPointDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(-_bulletHorizontalSpawnPointDistance, -_bulletVerticalSpawnPointDistance));

            foreach (var config in _gasterBlasterConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }
        }
    }
}