using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "four-side-sprays-attack-strategy", menuName = "Project/Encounters/Attack/DISCARDED/Sprays")]
    public class FourSideSprayAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField]
        private float _sprayDelaySeconds;

        [SerializeField]
        private float _lineSprayDelaySeconds;

        [SerializeField]
        private float _layerDelaySeconds;

        [SerializeField]
        private float _sprayEdgeDistance;

        [SerializeField]
        private float _sprayAngle;

        [SerializeField]
        private float _sprayBulletDelaySeconds;

        [SerializeField]
        private int _bulletsPerSpray;

        [SerializeField]
        private float _bulletSpeed;

        [SerializeField]
        private float _bulletLifeTimeSeconds;

        [SerializeField]
        private float _bulletFadeInTimeSeconds;

        [SerializeField]
        private float _bulletFadeOutTimeSeconds;

        protected override void OnValidate() {
            base.OnValidate();

            var totalFadeTimeSeconds = _bulletFadeInTimeSeconds + _bulletFadeOutTimeSeconds + 0.1f;

            if (totalFadeTimeSeconds > _bulletLifeTimeSeconds) {
                _bulletLifeTimeSeconds = totalFadeTimeSeconds;
            }
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            var horizontalSprays = new Spray[] {
                new(DodgeBox.RoundPosition + new Vector2(DodgeBox.Size.x / 2 + _sprayEdgeDistance, 0f), 90f),
                new(DodgeBox.RoundPosition + new Vector2(-DodgeBox.Size.x / 2 - _sprayEdgeDistance, 0f), 270f),
            };

            var verticalSprays = new Spray[] {
                new(DodgeBox.RoundPosition + new Vector2(0f, DodgeBox.Size.x / 2 + _sprayEdgeDistance), 180f),
                new(DodgeBox.RoundPosition + new Vector2(0f, -DodgeBox.Size.x / 2 - _sprayEdgeDistance), 0f),
            };

            for (int i = 0; i < horizontalSprays.Length; i++) {
                Routine.Run(SprayRoutine(horizontalSprays[i], cancellationToken));

                yield return Routine.WaitForSeconds(_lineSprayDelaySeconds);
            }

            yield return Routine.WaitForSeconds(_sprayDelaySeconds);

            for (int i = 0; i < verticalSprays.Length; i++) {
                Routine.Run(SprayRoutine(verticalSprays[i], cancellationToken));

                yield return Routine.WaitForSeconds(_lineSprayDelaySeconds);
            }
        }

        private IEnumerator<Routine> SprayRoutine(Spray spray, CancellationToken cancellationToken) {
            var angleStep = _sprayAngle / _bulletsPerSpray;
            var angleOffset = _bulletsPerSpray % 2 == 0 
                ? spray.Angle - _sprayAngle / 2
                : spray.Angle - _sprayAngle / 2 + angleStep / 2;

            for (int i = 0; i < _bulletsPerSpray; i++) {
                var position = spray.Position;
                var rotation = Quaternion.Euler(0f, 0f, angleOffset + angleStep * i);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                Routine.Run(PerformBulletLifeRoutine(bullet, cancellationToken));

                yield return Routine.WaitForSeconds(_sprayBulletDelaySeconds);
            }

            yield return Routine.WaitForSeconds(_layerDelaySeconds);

            var secondLayerBulletsAmount = _bulletsPerSpray - 1;
            var secondLayerSprayAngle = secondLayerBulletsAmount % 2 == 0
                ? _sprayAngle - angleStep * 2
                : _sprayAngle - angleStep * 3;

            angleOffset = secondLayerBulletsAmount % 2 == 0
                ? spray.Angle - secondLayerSprayAngle / 2
                : spray.Angle - secondLayerSprayAngle / 2 + angleStep / 2;

            for (int i = 0; i < secondLayerBulletsAmount; i++) {
                var position = spray.Position;
                var rotation = Quaternion.Euler(0f, 0f, angleOffset + angleStep * i);

                var bullet = Instantiate(_prefab, position, rotation);

                Routine.Run(PerformBulletLifeRoutine(bullet, cancellationToken));

                yield return Routine.WaitForSeconds(_sprayBulletDelaySeconds);
            }

            yield return Routine.WaitForSeconds(_layerDelaySeconds);

            angleStep = _sprayAngle / _bulletsPerSpray;
            angleOffset = _bulletsPerSpray % 2 == 0
                ? spray.Angle - _sprayAngle / 2
                : spray.Angle - _sprayAngle / 2 + angleStep / 2;

            for (int i = 0; i < _bulletsPerSpray; i++) {
                var position = spray.Position;
                var rotation = Quaternion.Euler(0f, 0f, angleOffset + angleStep * i);

                var bullet = Instantiate(_prefab, position, rotation);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                Routine.Run(PerformBulletLifeRoutine(bullet, cancellationToken));

                yield return Routine.WaitForSeconds(_sprayBulletDelaySeconds);
            }
        }

        private IEnumerator<Routine> PerformBulletLifeRoutine(Bullet bullet, CancellationToken cancellationToken) {
            var awaiter = Routine.Run(bullet.FadeInRoutine(0.5f, cancellationToken));

            while (!awaiter.IsComplete) {

                bullet.RawPosition += Time.deltaTime * _bulletSpeed * (Vector2)bullet.transform.up;

                yield return Routine.NextFrame();
            }

            var fullAlphaLifeTime = _bulletLifeTimeSeconds - _bulletFadeInTimeSeconds - _bulletFadeOutTimeSeconds;
            var elapsedTime = 0f;

            while (elapsedTime < fullAlphaLifeTime && !cancellationToken.IsCancellationRequested) {
                bullet.RawPosition += Time.deltaTime * _bulletSpeed * (Vector2)bullet.transform.up;
                elapsedTime += Time.deltaTime;

                yield return Routine.NextFrame();
            }

            awaiter = Routine.Run(bullet.FadeOutRoutine(0.5f, cancellationToken));

            while (!awaiter.IsComplete) {
                bullet.RawPosition += Time.deltaTime * _bulletSpeed * (Vector2)bullet.transform.up;

                yield return Routine.NextFrame();
            }

            Destroy(bullet.gameObject);
        }

        private class Spray {
            public Vector2 Position { get; set; }
            public float Angle { get; set; }

            public Spray(Vector2 position, float angle) {
                Position = position;
                Angle = angle;
            }
        }
    }
}
