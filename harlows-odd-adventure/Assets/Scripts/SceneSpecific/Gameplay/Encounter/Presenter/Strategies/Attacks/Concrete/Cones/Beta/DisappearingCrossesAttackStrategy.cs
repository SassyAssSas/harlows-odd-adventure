using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "beta-disappearing-crosses", menuName = "Project/Encounters/Attack/Traffic Cones/BETA/Disappearing Crosses", order = 4)]
    public class DisappearingCrossesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Timings")]
        [SerializeField, Min(0f)]
        private float _firstCrossSpawnTimeSeconds;

        [SerializeField, Min(0f)]
        private float _crossSpawnTimeSeconds;
        
        [Header("Star Properties")]
        [SerializeField, Min(1)]
        private int _bulletsPerStar;

        [SerializeField]
        private float _startRadius;

        [SerializeField, Min(0f)]
        private float _chargeRadius;

        [SerializeField, Min(0f)]
        private float _minRadius;

        [SerializeField, Min(0f)]
        private float _rotationAngles;

        [Header("Timings")]
        [SerializeField, Min(0f)]
        private float _chargeTimeSeconds;

        [SerializeField, Min(0f)]
        private float _moveInwardsTimeSeconds;

        [SerializeField, Min(0f)]
        private float _rotationTimeSeconds;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstCrossSpawnTimeSeconds, cancellationToken);

            var sign = RandomEx.Sign;

            while (!cancellationToken.IsCancellationRequested) {
                var bullets = new List<Bullet>(_bulletsPerStar);
                
                var angleOffset = RandomEx.Angle;
                var angleStep = 360f / _bulletsPerStar;

                for (int i = 0; i < _bulletsPerStar; i++) {
                    var angle = angleOffset + angleStep * i;

                    var position = Soul.RawPosition3D + Quaternion.Euler(0f, 0f, angle) * new Vector3(0f, _startRadius);
                    var rotation = Quaternion.Euler(0f, 0f, angle + 180f);

                    var bullet = Instantiate(_bulletPrefab, position, rotation);
                    bullet.SetLocalScale(2f);
                    bullet.Alpha = 0f;

                    bullets.Add(bullet);
                }

                var cross = new Cross(bullets, Soul.RawPosition, angleOffset, _startRadius, sign);

                Routine.Run(HandleCrossRoutine(cross, cancellationToken));

                sign = -sign;

                yield return Routine.WaitForSeconds(_crossSpawnTimeSeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleCrossRoutine(Cross cross, CancellationToken cancellationToken) {
            var angleStep = 360f / _bulletsPerStar;

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            Routine.Run(UpdateCrossRotationRoutine(cross, cts.Token));

            yield return Routine.DoOverTime(_chargeTimeSeconds, cancellationToken, (t) => {
                var radius = Mathf.Lerp(_startRadius, _chargeRadius, Easing.InOutSine(t));

                for (int i = 0; i < cross.Bullets.Count; i++) {
                    var bullet = cross.Bullets[i];

                    bullet.RawPosition3D = cross.Position3D + Quaternion.Euler(0f, 0f, cross.Angle + angleStep * i) * new Vector3(0f, radius);
                    bullet.Alpha = Easing.InSine(t);
                }
            });

            yield return Routine.DoOverTime(_moveInwardsTimeSeconds, cancellationToken, (t) => {
                var radius = Mathf.Lerp(_chargeRadius, _minRadius, Easing.InSine(t));
                var alphaT = Mathf.InverseLerp(0.8f, 1f, t);

                for (int i = 0; i < cross.Bullets.Count; i++) {
                    var bullet = cross.Bullets[i];

                    bullet.RawPosition3D = cross.Position3D + Quaternion.Euler(0f, 0f, cross.Angle + angleStep * i) * new Vector3(0f, radius);
                    bullet.Alpha = Easing.OutSine(1f - alphaT);
                }
            });

            cts.Cancel();
            cts.Dispose();
            cross.Dispose();
        }

        private IEnumerator<Routine> UpdateCrossRotationRoutine(Cross cross, CancellationToken cancellationToken) {
            var angleStep = 360f / _bulletsPerStar;

            var startRotation = cross.Angle;
            var targetRotation = cross.Angle + cross.RotationDirection * _rotationAngles;

            yield return Routine.DoOverTime(_rotationTimeSeconds, cancellationToken, (t) => {
                cross.Angle = Mathf.Lerp(startRotation, targetRotation, Easing.InOutSine(t));

                for (int i = 0; i < cross.Bullets.Count; i++) {
                    var angle = cross.Angle + angleStep * i;

                    cross.Bullets[i].SetRotationAngle(angle + 180f);
                }
            });
        }

        private class Cross : System.IDisposable {
            public List<Bullet> Bullets { get; }
            public Vector2 Position { get; }
            public float RotationDirection { get; }
            public Vector3 Position3D => Position;
            
            public float Angle { get; set; }
            public float Radius { get; set; }

            public Cross(List<Bullet> bullets, Vector2 position, float angle, float radius, float rotationDirection) {
                Bullets = bullets;
                Angle = angle;
                Position = position;
                Radius = radius;
                RotationDirection = rotationDirection;
            }

            public void Dispose() {
                Bullets.ClearAndDestroyMonoBehaviourGameObjects();
            }
        }
    }
}
