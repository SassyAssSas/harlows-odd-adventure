using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "spinning-cone-circles-attack-strategy", menuName = "Project/Attacks/Spinning Circles")]
    public class SpinningConeCirclesAttackStrategy : AttackStrategy {
        [SerializeField]
        private GameObject _trafficConeBulletPrefab;

        [SerializeField]
        private int _circlesAmount;

        [SerializeField]
        private float _spawnDelay;

        [SerializeField]
        private float _spawnRadius;

        [SerializeField]
        private int _conesPerCircle;

        [SerializeField]
        private float _circleRadius;

        [SerializeField]
        private float _circleRotationSpeed;

        [SerializeField]
        private float _circleMovementSpeed;

        [SerializeField]
        private float _circleLifeTimeSeconds;

        [SerializeField]
        private float _circleExpandTimeSeconds;

        [SerializeField]
        private float _attackTimeSeconds;

        public override IEnumerator<Routine> PerformAttackRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default) {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(PerformAttackInternalRoutine(dodgeBox, soul, cts.Token));

            yield return Routine.WaitForSeconds(_attackTimeSeconds);

            cts.Cancel();
            cts.Dispose();
        }

        private IEnumerator<Routine> PerformAttackInternalRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken) {
            for (int i = 0; i < _circlesAmount; i++) {
                Routine.Run(SpawnCircleRoutine(dodgeBox, soul, cancellationToken));

                yield return Routine.WaitForSeconds(_spawnDelay);
            }
        }

        private IEnumerator<Routine> SpawnCircleRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken) {
            var spawnedBullets = new List<GameObject>();

            var step = 360f / _conesPerCircle;
            var moveClockwise = Random.value > 0.5f;

            var circleCenterPosition = Quaternion.Euler(0f, 0f, Random.Range(0, 360f)) * new Vector2(0f, _spawnRadius) + dodgeBox.RoundPosition3D;
            var movementDirection = (soul.transform.position - circleCenterPosition).normalized;

            for (int i = 0; i < _conesPerCircle; i++) {
                var angleOffset = step * i;
                var position = Quaternion.Euler(0f, 0f, angleOffset) * new Vector2(0f, _circleRadius) + circleCenterPosition;

                spawnedBullets.Add(Instantiate(_trafficConeBulletPrefab, position, new(), dodgeBox.transform));
            }

            var elapsedTime = 0f;

            var angle = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _circleExpandTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _circleExpandTimeSeconds)
                    : 1f;

                var centerDistance = Mathf.Lerp(0f, _circleRadius, elapsedTime);

                angle = moveClockwise
                    ? elapsedTime * _circleRotationSpeed
                    : elapsedTime * -_circleRotationSpeed;

                circleCenterPosition += Time.deltaTime * _circleMovementSpeed * movementDirection;
            
                for (int i = 0; i < spawnedBullets.Count; i++) {
                    var angleOffset = step * i;

                    var position = Quaternion.Euler(0f, 0f, angle + angleOffset) * new Vector2(0f, centerDistance) + circleCenterPosition;

                    spawnedBullets[i].transform.position = position;
                }

                yield return Routine.NextFrame();
            }

            while (elapsedTime != _circleLifeTimeSeconds && !cancellationToken.IsCancellationRequested) {
                elapsedTime = Mathf.Clamp(elapsedTime + Time.deltaTime, 0f, _circleLifeTimeSeconds);

                angle = moveClockwise
                    ? elapsedTime * _circleRotationSpeed
                    : elapsedTime * -_circleRotationSpeed;

                circleCenterPosition += Time.deltaTime * _circleMovementSpeed * movementDirection;

                for (int i = 0; i < spawnedBullets.Count; i++) {
                    var angleOffset = step * i;

                    var position = Quaternion.Euler(0f, 0f, angle + angleOffset) * new Vector2(0f, _circleRadius) + circleCenterPosition;

                    spawnedBullets[i].transform.position = position;
                }

                yield return Routine.NextFrame();
            }

            foreach (var bullet in spawnedBullets) {
                Destroy(bullet);
            }
        }
    }
}
