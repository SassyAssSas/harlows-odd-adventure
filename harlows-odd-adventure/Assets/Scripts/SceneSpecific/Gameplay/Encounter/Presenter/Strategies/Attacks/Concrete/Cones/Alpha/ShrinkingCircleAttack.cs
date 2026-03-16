using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "alpha-shrinking-circles", menuName = "Project/Encounters/Attack/Traffic Cones/ALPHA/Shrinking Circles", order = 0)]
    public class ShrinkingCircleAttack : AttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField, Min(0)]
        private int _circlesAmount;

        [Header("Spawn Delays")]
        [SerializeField, Min(0)]
        private float _spawnDelayTimeSeconds;

        [Header("Circle Properties")]
        [SerializeField, Min(0)]
        private int _fullCircleConesAmount;

        [SerializeField, Min(0)]
        private int _holeSizeConesAmount;

        [SerializeField, Min(0)]
        private float _startRadius;

        [SerializeField, Min(0)]
        private float _circularMovementDistance;

        [SerializeField, Min(0)]
        private float _shrinkTimeSeconds;
        
        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBullet = 1;

        [Header("Visuals")]
        [SerializeField, Min(0)]
        private float _bulletFadeInTimeSeconds;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken = default) {
            for (int i = 0; i < _circlesAmount; i++) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                Routine.Run(SpawnCircleRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(_spawnDelayTimeSeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnCircleRoutine(CancellationToken cancellationToken) {
            var step = 360f / _fullCircleConesAmount;
            var conesToSpawn = _fullCircleConesAmount - _holeSizeConesAmount;

            var angleOffset = Random.Range(0f, 359f);

            var moveClockwise = Random.value > 0.5f;

            var spawnedBullets = new List<Bullet>(conesToSpawn);

            for (int i = 0; i < conesToSpawn; i++) {
                var angle = step * i + angleOffset;
                var spawnPosition = Quaternion.Euler(0f, 0f, angle) * new Vector2(0f, _startRadius) + DodgeBox.RoundPosition3D;
                var spawnRotation = moveClockwise
                    ? Quaternion.Euler(0f, 0f, angle - 90f)
                    : Quaternion.Euler(0f, 0f, angle + 90f);

                var bullet = Instantiate(_prefab, spawnPosition, spawnRotation, DodgeBox.transform);
                bullet.SetLocalScale(2);
                bullet.TensionPoints = _tensionPointsPerBullet;

                Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                spawnedBullets.Add(bullet);
            }

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _shrinkTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _shrinkTimeSeconds)
                    : 1f;

                var circularDistance = Mathf.Lerp(0f, _circularMovementDistance, elapsedTime);
                var distanceFromCenter = Mathf.Lerp(_startRadius, 0f, elapsedTime);

                for (int i = 0; i < spawnedBullets.Count; i++) {
                    var angle = step * i + angleOffset;
                    var position = moveClockwise
                        ? Quaternion.Euler(0f, 0f, angle - circularDistance) * new Vector2(0f, distanceFromCenter) + DodgeBox.RoundPosition3D
                        : Quaternion.Euler(0f, 0f, angle + circularDistance) * new Vector2(0f, distanceFromCenter) + DodgeBox.RoundPosition3D;

                    var rotation = moveClockwise
                        ? Quaternion.Euler(0f, 0f, angle - circularDistance - 90f - Mathf.Lerp(0f, 90f, elapsedTime))
                        : Quaternion.Euler(0f, 0f, angle + circularDistance + 90f + Mathf.Lerp(0f, 90f, elapsedTime));


                    spawnedBullets[i].transform.SetPositionAndRotation(position, rotation);
                }

                yield return Routine.NextFrame();
            }

            foreach (var bullet in spawnedBullets) {
                Destroy(bullet.gameObject);
            }
        }
    }
}
