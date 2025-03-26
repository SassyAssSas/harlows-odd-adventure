using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New Attack", menuName = "Project/Attacks/Shrinking Circle")]
    public class ShrinkingCircleAttack : AttackStrategy {
        [SerializeField]
        private GameObject _trafficConeBulletPrefab;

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

        [SerializeField, Min(0)]
        private float _spawnDelayTimeSeconds;

        [SerializeField, Min(0)]
        private int _circlesAmount;

        [SerializeField, Min(0)]
        private float _attackTimeSeconds;

        private CancellationTokenSource cts;

        public override IEnumerator<Routine> PerformAttackRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(PerformAttackInternalRoutine(dodgeBox, soul, cts.Token));

            yield return Routine.WaitForSeconds(_attackTimeSeconds);

            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        private IEnumerator<Routine> PerformAttackInternalRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken) {
            for (int i = 0; i < _circlesAmount; i++) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                Routine.Run(SpawnCircleRoutine(dodgeBox, soul, cts.Token));

                yield return Routine.WaitForSeconds(_spawnDelayTimeSeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnCircleRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken) {
            var step = 360f / _fullCircleConesAmount;
            var conesToSpawn = _fullCircleConesAmount - _holeSizeConesAmount;

            var angleOffset = Random.Range(0f, 359f);

            var moveClockwise = Random.value > 0f;

            var spawnedBullets = new List<BulletMetadata>(conesToSpawn);

            for (int i = 0; i < conesToSpawn; i++) {
                var angle = step * i + angleOffset;
                var spawnPosition = Quaternion.Euler(0f, 0f, angle) * new Vector2(0f, _startRadius) + dodgeBox.RoundPosition3D;
                var spawnRotation = moveClockwise
                    ? Quaternion.Euler(0f, 0f, angle - 90f)
                    : Quaternion.Euler(0f, 0f, angle + 90f);

                spawnedBullets.Add(new(Instantiate(_trafficConeBulletPrefab, spawnPosition, spawnRotation, dodgeBox.transform)));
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
                        ? Quaternion.Euler(0f, 0f, angle - circularDistance) * new Vector2(0f, distanceFromCenter) + dodgeBox.RoundPosition3D
                        : Quaternion.Euler(0f, 0f, angle + circularDistance) * new Vector2(0f, distanceFromCenter) + dodgeBox.RoundPosition3D;

                    var rotation = moveClockwise
                        ? Quaternion.Euler(0f, 0f, angle - circularDistance - 90f - Mathf.Lerp(0f, 90f, elapsedTime))
                        : Quaternion.Euler(0f, 0f, angle + circularDistance + 90f + Mathf.Lerp(0f, 90f, elapsedTime));
                        

                    spawnedBullets[i].Bullet.transform.SetPositionAndRotation(position, rotation);
                }

                yield return Routine.NextFrame();
            }

            foreach (var metadata in spawnedBullets) {
                Destroy(metadata.Bullet); // TODO: Use pool
            }
        }

        private class BulletMetadata {
            public GameObject Bullet { get; private set; }

            public BulletMetadata(GameObject bullet) {
                Bullet = bullet;
            }
        }
    }
}
