using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "encasing-circle-attack-module", menuName = "Project/Encounters/Attack Module/Encasing Circle Module")]
    public class EncasingCircleAttackModule : AttackModule {
        [SerializeField]
        private Bullet _prefab;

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

        protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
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
                bullet.SortingOrder = -1;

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
