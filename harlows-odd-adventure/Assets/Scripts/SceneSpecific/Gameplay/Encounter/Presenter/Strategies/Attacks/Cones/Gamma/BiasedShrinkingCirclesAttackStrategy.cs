using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "biased-shrinking-circles-attack-strategy", menuName = "Project/Attacks/Gamma Cone/Biased Circles")]
    public class BiasedShrinkingCirclesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField]
        private float _startAttackDelay;

        [SerializeField]
        private float _circleSpawnDelaySeconds;

        [SerializeField]
        private int _bulletsPerCircle;

        [SerializeField]
        private float _startRadius;

        [SerializeField]
        private float _targetRadius;

        [SerializeField]
        private float _circleRotationAngles;

        [SerializeField]
        private float _circleShrinkTimeSeconds;

        [SerializeField]
        private float _circleShrinkedPhaseTimeSeconds;

        [SerializeField]
        private float _circleGrowTimeSeconds;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_startAttackDelay);

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(SpawnCircleRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(_circleSpawnDelaySeconds);
            }
        }

        private IEnumerator<Routine> SpawnCircleRoutine(CancellationToken cancellationToken) {
            var bullets = new List<Bullet>();

            var center = CreateNextCircleCenterPosition();

            var angleStep = 360f / _bulletsPerCircle;
            var rotationDirection = Random.Range(0, 2) == 0
                ? 1f
                : -1f;

            for (int i = 0; i < _bulletsPerCircle; i++) {
                var angle = angleStep * i;
                var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * _startRadius) + center;
                var rotation = Quaternion.Euler(0f, 0f, rotationDirection * 90f + angle);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.Alpha = 0f;

                bullets.Add(bullet);
            }

            var circle = new Circle(bullets, center);

            yield return Routine.WaitForSubroutine(ShrinkCircleRoutine(circle, rotationDirection, cancellationToken));

            yield return Routine.WaitForSubroutine(GrowCircleRoutine(circle, rotationDirection, cancellationToken));

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> ShrinkCircleRoutine(Circle circle, float rotationDirection, CancellationToken cancellationToken) {
            var elapsedTime = 0f;
            var angleStep = 360f / _bulletsPerCircle;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _circleShrinkTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _circleShrinkTimeSeconds)
                    : 1f;

                var radius = Mathf.Lerp(_startRadius, _targetRadius, Easing.OutSine(elapsedTime));
                var angleOffset = Mathf.Lerp(0f, _circleRotationAngles * rotationDirection, elapsedTime) + circle.Angle;

                for (int i = 0; i < circle.Bullets.Count; i++) {
                    var bullet = circle.Bullets[i];

                    var angle = angleStep * i + angleOffset;
                    var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * radius) + circle.Center;
                    var rotation = Quaternion.Euler(0f, 0f, rotationDirection * 90f + angle);

                    bullet.RawPosition = position;
                    bullet.transform.rotation = rotation;
                    bullet.Alpha = Mathf.Clamp01(elapsedTime * 4);
                }

                yield return Routine.NextFrame();
            }

            circle.Angle += _circleRotationAngles * rotationDirection;
        }

        private IEnumerator<Routine> GrowCircleRoutine(Circle circle, float rotationDirection, CancellationToken cancellationToken) {
            var elapsedTime = 0f;
            var angleStep = 360f / _bulletsPerCircle;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _circleShrinkTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _circleShrinkTimeSeconds)
                    : 1f;

                var radius = Mathf.Lerp(_targetRadius, _startRadius, Easing.InSine(elapsedTime));
                var angleOffset = Mathf.Lerp(0f, _circleRotationAngles * rotationDirection, elapsedTime) + circle.Angle;

                for (int i = 0; i < circle.Bullets.Count; i++) {
                    var bullet = circle.Bullets[i];

                    var angle = angleStep * i + angleOffset;
                    var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * radius) + circle.Center;
                    var rotation = Quaternion.Euler(0f, 0f, angle + rotationDirection * 90f);

                    bullet.Alpha = 1f - Mathf.Clamp01((elapsedTime - 0.75f) * 4);
                    bullet.RawPosition = position;
                    bullet.transform.rotation = rotation;
                }

                yield return Routine.NextFrame();
            }

            circle.Angle += _circleRotationAngles * rotationDirection;
        }

        private Vector3 CreateNextCircleCenterPosition() {
            var dodgeBoxCenterDirection = (DodgeBox.RoundPosition - Soul.RoundPosition).normalized;

            if (dodgeBoxCenterDirection == Vector2.zero) {
                return DodgeBox.RoundPosition + new Vector2(Random.Range(-2f, 2f), Random.Range(-1.5f, 1.5f));
            }

            var rotationBias = Quaternion.Euler(0f, 0f, Random.Range(-30f, 30f));
            var distance = Random.Range(0.75f, 1.5f);

            return Soul.RoundPosition3D + rotationBias * dodgeBoxCenterDirection * distance;
        }

        private class Circle {
            public List<Bullet> Bullets { get; }
            public Vector3 Center { get; set; }
            public float Angle { get; set; }

            public Circle(List<Bullet> bullets, Vector3 center) {
                Bullets = bullets;
                Center = center;
            }
        }
    }
}
