using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "alpha-spinning-cone-shapes", menuName = "Project/Encounters/Attack/Traffic Cones/ALPHA/Spinning Shapes", order = 0)]
    public class SpinningConeCirclesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField]
        private int _circlesAmount;

        [SerializeField]
        private float _initialSpawnDelay;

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

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSeconds(_initialSpawnDelay);

            for (int i = 0; i < _circlesAmount; i++) {
                var side = i % 2 == 0 ? -1 : 1;    

                Routine.Run(SpawnMovingCirclesRoutine(side, cancellationToken));   
                
                yield return Routine.WaitForSeconds(_spawnDelay);
            }
        }

        private IEnumerator<Routine> SpawnMovingCirclesRoutine(int side, CancellationToken cancellationToken) {
            var spawnedBullets = new List<Bullet>();

            var step = 360f / _conesPerCircle;
            var moveClockwise = Random.value > 0.5f;

            var circleCenterPosition = Quaternion.Euler(0f, 0f, side * Random.Range(45f, 135f)) * new Vector2(0f, _spawnRadius) + DodgeBox.RoundPosition3D;
            var movementDirection = Quaternion.Euler(0f, 0f, Random.Range(-5f, 5f)) * (Soul.transform.position - circleCenterPosition).normalized;

            for (int i = 0; i < _conesPerCircle; i++) {
                var angleOffset = step * i;
                var position = Quaternion.Euler(0f, 0f, angleOffset) * new Vector2(0f, _circleRadius) + circleCenterPosition;

                var bullet = Instantiate(_prefab, position, new(), DodgeBox.transform);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                spawnedBullets.Add(bullet);
            }

            var elapsedTime = 0f;

            var angle = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _circleExpandTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _circleExpandTimeSeconds)
                    : 1f;

                var centerDistanceT = Easing.OutQuad(elapsedTime);
                var centerDistance = Mathf.Lerp(0f, _circleRadius, centerDistanceT);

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
                    spawnedBullets[i].Alpha = Mathf.Clamp01(Mathf.Abs(elapsedTime - _circleLifeTimeSeconds - 0.1f));
                }

                yield return Routine.NextFrame();
            }

            foreach (var bullet in spawnedBullets) {
                Destroy(bullet.gameObject);
            }
        }
    }
}
