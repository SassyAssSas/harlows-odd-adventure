using System.Collections.Generic;
using System.Threading;
using ModestTree;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gamma-following-exploding-circles", menuName = "Project/Encounters/Attack/Traffic Cones/GAMMA/Following Exploding Circles")]
    public class FollowingExplodingCirclesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnAreasHorizontalDistance;

        [SerializeField]
        private Vector2 _spawnAreasSize;

        [Header("Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstCircleSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _circlesSpawnDelaySeconds;

        [Header("Circles Properties")]
        [SerializeField]
        private int _bulletsPerCircle;

        [SerializeField]
        private float _circleRadius;

        [SerializeField]
        private float _circleRotationSpeed;

        [SerializeField]
        private float _circleInitialMovementSpeed;

        [SerializeField]
        private float _circleMaxMovementSpeed;

        [SerializeField]
        private float _circleMovementSpeedAcceleration;

        [SerializeField, Min(0f)]
        private float _circleSoulTargetDistance;

        [SerializeField]
        private float _circleBulletRotationOffset;

        [Header("Bullets")]
        [SerializeField]
        private float _bulletsRotationTimeSeconds;

        [SerializeField]
        private float _bulletsInitialMovemementSpeed;

        [SerializeField]
        private float _bulletsMaxMovementSpeed;

        [SerializeField]
        private float _bulletsMovementSpeedAcceleration;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                SpawnCirclesRoutine(cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnCirclesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstCircleSpawnDelaySeconds, cancellationToken);

            var angleStep = 360f / _bulletsPerCircle;
            var rightSide = RandomEx.Boolean;

            while (!cancellationToken.IsCancellationRequested) {
                var spawnAreaSign = rightSide ? 1f : -1f;

                Vector3 center = RandomEx.GetPositionWithinBounds(DodgeBox.transform.position + new Vector3(_spawnAreasHorizontalDistance * spawnAreaSign, 0f), _spawnAreasSize);
                var rotaitonSign = RandomEx.Sign;

                var bullets = new List<Bullet>();

                for (int i = 0; i < _bulletsPerCircle; i++) {    
                    var position = center + Quaternion.Euler(0f, 0f, angleStep * i) * new Vector3(0f, _circleRadius);
                    var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, angleStep * i + (_circleBulletRotationOffset + 90f) * rotaitonSign));
                    bullet.SetLocalScale(2);
                    Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                    bullets.Add(bullet);
                }

                var targetOffset = new Vector2(spawnAreaSign * _circleSoulTargetDistance, 0);
                var circle = new Circle(bullets, center, rotaitonSign, targetOffset, _circleInitialMovementSpeed);

                Routine.Run(HandleCircleRoutine(circle, cancellationToken));

                rightSide = !rightSide;

                yield return Routine.WaitForSeconds(_circlesSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleCircleRoutine(Circle circle, CancellationToken cancellationToken) {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(RotateCircleRoutine(circle, cts.Token));

            yield return Routine.WaitForSubroutine(CircleFollowSoulRoutine(circle, cancellationToken));

            cts.Cancel();
            cts.Dispose();

            yield return Routine.WaitForSubroutine(ExplodeCircleRoutine(circle, cancellationToken));

            circle.Destroy();
        }

        private IEnumerator<Routine> ExplodeCircleRoutine(Circle circle, CancellationToken cancellationToken) {
            var cameraBounds = Camera.main.GetBounds(Vector2.one);

            var angleStep = 360f / _bulletsPerCircle;

            var startAngle = circle.Angle + circle.RotationDirection * (_circleBulletRotationOffset + 90f);
            var targetAngle = startAngle - circle.RotationDirection * (_circleBulletRotationOffset + 90f);

            yield return Routine.DoOverTime(_bulletsRotationTimeSeconds, cancellationToken, (t) => {
                for (int i = 0; i < circle.Bullets.Count; i++) {
                    var bullet = circle.Bullets[i];

                    var offset = angleStep * i;
                    var angle = Mathf.LerpUnclamped(startAngle + offset, targetAngle + offset, Easing.OutBack(t, 2f));

                    bullet.transform.eulerAngles = bullet.transform.eulerAngles.But(z: angle);
                }
            });

            var movementSpeed = _bulletsInitialMovemementSpeed;

            while (circle.Bullets.Count != 0 && !cancellationToken.IsCancellationRequested) {
                movementSpeed += Time.deltaTime * _bulletsMovementSpeedAcceleration;
                if (movementSpeed > _bulletsMaxMovementSpeed) {
                    movementSpeed = _bulletsMaxMovementSpeed;
                }

                for (int i = circle.Bullets.Count - 1; i >= 0; i--) {
                    var bullet = circle.Bullets[i];
                    bullet.RawPosition3D += Time.deltaTime * movementSpeed * bullet.transform.up;

                    if (!cameraBounds.Contains(bullet.RawPosition)) {
                        circle.Bullets.RemoveAt(i);
                        Destroy(bullet.gameObject);
                    }
                }
                
                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> CircleFollowSoulRoutine(Circle circle, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                var targetPosition = Soul.RawPosition; // + circle.TargetOffset;
                var direction = (targetPosition - circle.Center).normalized;

                circle.MovementSpeed += Time.deltaTime * _circleMovementSpeedAcceleration;
                if (circle.MovementSpeed > _circleMaxMovementSpeed) {
                    circle.MovementSpeed = _circleMaxMovementSpeed;
                }

                circle.Center += Time.deltaTime * circle.MovementSpeed * direction;

                if (Mathf.Abs(circle.Center.x - Soul.RawPosition.x) < _circleSoulTargetDistance) {
                    break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> RotateCircleRoutine(Circle circle, CancellationToken cancellationToken) {
            var angleStep = 360f / _bulletsPerCircle;

            while (!cancellationToken.IsCancellationRequested) {
                circle.Angle += Time.deltaTime * _circleRotationSpeed * circle.RotationDirection;

                for (int i = 0; i < circle.Bullets.Count; i++) {
                    var bullet = circle.Bullets[i];

                    var rotation = Quaternion.Euler(0f, 0f, circle.Angle + angleStep * i + circle.RotationDirection * (_circleBulletRotationOffset + 90f));
                    var position = (Vector3)circle.Center + Quaternion.Euler(0f, 0f, circle.Angle + angleStep * i) * new Vector3(0f, _circleRadius);

                    bullet.SetRawPositionAndRotation(position, rotation);
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_spawnAreasHorizontalDistance, 0f), _spawnAreasSize);
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_spawnAreasHorizontalDistance, 0f), _spawnAreasSize);
        }

        private class Circle {
            public List<Bullet> Bullets { get; private set; }

            public float Angle { get; set; }
            public float MovementSpeed { get; set; }

            public Vector2 Center { get; set; }

            public Vector2 TargetOffset { get; set; }
            
            public float RotationDirection { get; set; }
            
            public Circle(List<Bullet> bullets, Vector2 center, float rotationDirection, Vector2 targetOffset, float movementSpeed) {
                Bullets = bullets;
                RotationDirection = rotationDirection;
                Center = center;
                TargetOffset = targetOffset;
                MovementSpeed = movementSpeed;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    Object.Destroy(bullet.gameObject);
                }
            }
        }
    }
}
