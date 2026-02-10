using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "omega-whirpool-bursts", menuName = "Project/Encounters/Attack/Traffic Cones/OMEGA/Whirpool Bursts", order = 4)]
    public class WhirpoolBurstsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Bursts")]
        [SerializeField]
        private Vector2[] _burstPositions;

        [SerializeField, Min(1)]
        private int _bulletsPerBurst;

        [SerializeField, Min(0f)]
        private float _firstBurstDelaySeconds;

        [SerializeField, Min(0f)]
        private float _burstDelaySeconds;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        [SerializeField, Min(0f)]
        private float _bulletFadeOutTimeSeconds;

        [SerializeField]
        private float _bulletLifeTimeSeconds;

        [Header("Bullet Offsets")]
        [SerializeField, Min(0f)]
        private float _minInitialDistance;

        [SerializeField, Min(0f)]
        private float _maxInitialDistance;

        [SerializeField, Min(0f)]
        private float _maxAngleOffset;

        [Header("Center Distancing Speed")]
        [SerializeField, Min(0f)]
        private float _bulletInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMaxMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMovementAcceleration;

        [Header("Rotation Speed")]
        [SerializeField, Min(0f)]
        private float _bulletInitialRotationSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMaxRotationSpeed;

        [SerializeField, Min(0f)]
        private float _bulletRotationAcceleration;

        private List<Burst> bursts;

        protected override void OnValidate() {
            base.OnValidate();

            _burstPositions ??= System.Array.Empty<Vector2>();
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bursts = new();

            yield return Routine.WaitForAll(
                SpawnBulletsRoutine(cancellationToken),
                HandleBulletsMovementRoutine(cancellationToken)
            );

            foreach (var burst in bursts) {
                burst.Destroy();
            }

            bursts.Clear();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBurstDelaySeconds, cancellationToken);

            var angleStep = 360f / _bulletsPerBurst;
            var direction = Random.Range(0, 2) == 0 ? 1f : -1f;

            while (!cancellationToken.IsCancellationRequested) {
                foreach (var burstPosition in _burstPositions) {
                    Vector3 center = DodgeBox.RawPosition + burstPosition;

                    var bullets = new List<BulletMetadata>();

                    for (int i = 0; i < _bulletsPerBurst; i++) {
                        var distanceOffset = Random.Range(_minInitialDistance, _maxInitialDistance);
                        var angleOffset = Random.Range(-_maxAngleOffset, _maxAngleOffset);

                        var rotation = Quaternion.Euler(0f, 0f, angleStep * i + angleOffset);
                        var position = center + rotation * new Vector3(0f, distanceOffset);

                        var bullet = Instantiate(_bulletPrefab, position, rotation);
                        bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                        Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                        var metadata = new BulletMetadata(bullet, angleStep * i, angleOffset, distanceOffset);

                        bullets.Add(metadata);
                    }

                    var burst = new Burst(bullets, center, direction, _bulletInitialMovementSpeed, _bulletInitialRotationSpeed);

                    bursts.Add(burst);
                }

                direction = -direction;

                yield return Routine.WaitForSeconds(_burstDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bursts.Count - 1; i >= 0; i--) {
                    var burst = bursts[i];

                    foreach (var metadata in burst.Bullets) {
                        metadata.Distance += Time.deltaTime * burst.MovementSpeed;
                        metadata.Angle += Time.deltaTime * burst.RotationSpeed * burst.Direction;

                        var position = Quaternion.Euler(0f, 0f, metadata.Angle + metadata.AngleOffset) * new Vector3(0f, metadata.Distance) + (Vector3)burst.Center;
                        var delta = position - metadata.Bullet.RawPosition3D;

                        metadata.Bullet.RawPosition3D = position;
                        metadata.Bullet.transform.up = delta;

                        if (!metadata.Bullet.IsFadingOut && burst.Lifetime > _bulletLifeTimeSeconds) {
                            Routine.Run(metadata.Bullet.FadeOutRoutine(_bulletFadeOutTimeSeconds, cancellationToken));
                        }
                    }

                    if (burst.Bullets.Any(m => m.Bullet.Alpha == 0f)) {
                        burst.Destroy();
                        bursts.RemoveAt(i);
                        continue;    
                    }

                    burst.MovementSpeed += _bulletMovementAcceleration * Time.deltaTime;

                    if (burst.MovementSpeed > _bulletMaxMovementSpeed) {
                        burst.MovementSpeed = _bulletMaxMovementSpeed;
                    }

                    burst.RotationSpeed += _bulletRotationAcceleration * Time.deltaTime;

                    if (burst.RotationSpeed > _bulletMaxRotationSpeed) {
                        burst.RotationSpeed = _bulletMaxRotationSpeed;
                    }

                    burst.Lifetime += Time.deltaTime;
                }
                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            foreach (var position in _burstPositions) {
                Gizmos.DrawCube(dodgeBox.transform.position + (Vector3)position, new Vector3(0.25f, 0.25f));
            }
        }

        private class Burst {
            public List<BulletMetadata> Bullets { get; }
            public Vector2 Center { get; set; }

            private float _direction;
            public float Direction {
                get => _direction;
                set => _direction = Mathf.Sign(value);
            }

            public float MovementSpeed { get; set; }
            public float RotationSpeed { get; set; }
            public float Lifetime { get; set; }

            public Burst(List<BulletMetadata> bullets, Vector2 center, float direction, float movementSpeed, float rotationSpeed) {
                Bullets = bullets;
                Center = center;
                Direction = direction;
                MovementSpeed = movementSpeed;
                RotationSpeed = rotationSpeed;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    bullet.Destroy();
                }

                Bullets.Clear();
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; }
            public float AngleOffset { get; }

            public float Distance { get; set; }
            public float Angle { get; set; }

            public BulletMetadata(Bullet bullet, float angle, float angleOffset, float distance) {
                Bullet = bullet;
                AngleOffset = angleOffset;
                Distance = distance;
                Angle = angle;
            }

            public void Destroy() {
                Object.Destroy(Bullet.gameObject);
            }
        }
    }
}
