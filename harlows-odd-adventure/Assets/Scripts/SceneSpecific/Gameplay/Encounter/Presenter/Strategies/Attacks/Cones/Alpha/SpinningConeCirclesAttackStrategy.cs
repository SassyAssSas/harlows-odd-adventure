using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "spinning-cone-circles-attack-strategy", menuName = "Project/Attacks/Alpha Cone/Spinning Circles")]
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

        [Header("Encasing")]
        [SerializeField]
        private bool _spawnEncasingCircle;

        [SerializeField]
        private int _encasingCircleConesAmount;

        [SerializeField]
        private float _encasingCircleStartRadius;

        [SerializeField]
        private float _encasingCircleTargetRadius;

        [SerializeField]
        private float _circleShrinkTimeSeconds;

        [SerializeField]
        private float _encasingCircleRotationSpeed;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken = default) {
            if (_spawnEncasingCircle) {
                Routine.Run(SpawnEncasingCircleRoutine(cancellationToken));
            }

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

        private IEnumerator<Routine> SpawnEncasingCircleRoutine(CancellationToken cancellationToken) {
            var bullets = new List<Bullet>();

            var angleStep = 360f / _encasingCircleConesAmount;
            var rotationDirection = Random.Range(0, 2) == 0
                ? 1f
                : -1f;

            for (int i = 0; i < _encasingCircleConesAmount; i++) {
                var angle = angleStep * i;
                var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * _encasingCircleStartRadius) + DodgeBox.RawPosition3D;
                var rotation = Quaternion.Euler(0f, 0f, rotationDirection * 90f + angle);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.Alpha = 0f;

                bullets.Add(bullet);
            }
            
            var elapsedTime = 0f;
            var circleAngle = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _circleShrinkTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _circleShrinkTimeSeconds)
                    : 1f;

                var radius = Mathf.Lerp(_encasingCircleStartRadius, _encasingCircleTargetRadius, Easing.OutSine(elapsedTime));
                circleAngle += Time.deltaTime * _encasingCircleRotationSpeed * rotationDirection;

                for (int i = 0; i < _encasingCircleConesAmount; i++) {
                    var bullet = bullets[i];

                    var angle = circleAngle + angleStep * i;
                    var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * radius) + DodgeBox.RoundPosition3D;
                    var rotation = Quaternion.Euler(0f, 0f, rotationDirection * 90f + angle);

                    bullet.RawPosition = position;
                    bullet.transform.rotation = rotation;
                    bullet.Alpha = Mathf.Clamp01(elapsedTime * 4);
                }

                yield return Routine.NextFrame();
            }

            while (!cancellationToken.IsCancellationRequested) {
                circleAngle += Time.deltaTime * _encasingCircleRotationSpeed * rotationDirection;

                for (int i = 0; i < _encasingCircleConesAmount; i++) {
                    var bullet = bullets[i];

                    var angle = circleAngle + angleStep * i;
                    var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * _encasingCircleTargetRadius) + DodgeBox.RoundPosition3D;
                    var rotation = Quaternion.Euler(0f, 0f, rotationDirection * 90f + angle);

                    bullet.RawPosition = position;
                    bullet.transform.rotation = rotation;
                }

                yield return Routine.NextFrame();
            }

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }
            
            bullets.Clear();
        }
    }
}
