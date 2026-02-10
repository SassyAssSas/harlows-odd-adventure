using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "corner-sprays", menuName = "Project/Encounters/Attack/DISCARDED/Corner Sprays")]
    public class CornerSpraysAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Sprays")]
        [SerializeField, Min(1)]
        private int _bulletsPerSpray;

        [SerializeField, Min(0)]
        private float _sprayDelaySeconds;

        [SerializeField, Min(0)]
        private float _sprayMargin;

        [Header("Bullets")]
        [SerializeField]
        private float _bulletMovementSpeed;

        private List<Bullet> bullets;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();

            yield return Routine.WaitForAll(
                Routine.Run(SpawnBulletsRoutine(cancellationToken)),
                Routine.Run(HandleBulletsMovementRoutine(cancellationToken))
            );

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            var halfWidth = DodgeBox.Size.x / 2;
            var halfHeight = DodgeBox.Size.y / 2;

            var sprays = new Spray[] {
                new(DodgeBox.RawPosition + new Vector2(-halfWidth - _sprayMargin, halfHeight + _sprayMargin), 225f, 90f), // Top Left
                new(DodgeBox.RawPosition + new Vector2(halfWidth + _sprayMargin, halfHeight + _sprayMargin), 135f, 90f),  // Top Right
                new(DodgeBox.RawPosition + new Vector2(-halfWidth - _sprayMargin, -halfHeight - _sprayMargin), 315f, 90f), // Bottom Left
                new(DodgeBox.RawPosition + new Vector2(halfWidth + _sprayMargin, -halfHeight - _sprayMargin), 45f, 90f), // Bottom Right
            };

            while (!cancellationToken.IsCancellationRequested) {
                foreach (var spray in sprays) {
                    var startAngle = spray.Rotation - spray.Angle / 2;
                    var step = spray.Angle / (_bulletsPerSpray - 1);

                    for (int i = 0; i < _bulletsPerSpray; i++) {
                        var bullet = Instantiate(_bulletPrefab, spray.Position, Quaternion.Euler(0f, 0f, startAngle + step * i));
                        bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                        bullets.Add(bullet);
                    }

                    yield return Routine.WaitForSeconds(_sprayDelaySeconds, cancellationToken);
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var bullet in bullets) {
                    bullet.transform.position += _bulletMovementSpeed * Time.deltaTime * bullet.transform.up;
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var halfWidth = dodgeBox.Size.x / 2;
            var halfHeight = dodgeBox.Size.y / 2;

            var sprays = new Spray[] {
                new(dodgeBox.transform.position + new Vector3(-halfWidth - _sprayMargin, halfHeight + _sprayMargin), 215f, 90f), // Top Left
                new(dodgeBox.transform.position + new Vector3(halfWidth + _sprayMargin, halfHeight + _sprayMargin), 135f, 90f),  // Top Right
                new(dodgeBox.transform.position + new Vector3(-halfWidth - _sprayMargin, -halfHeight - _sprayMargin), 315f, 90f), // Bottom Left
                new(dodgeBox.transform.position + new Vector3(halfWidth + _sprayMargin, -halfHeight - _sprayMargin), 45f, 90f), // Bottom Right
            };


            Gizmos.color = Color.purple;

            foreach (var spray in sprays) {
                Gizmos.DrawCube(spray.Position, new(0.25f, 0.25f));
            }
        }

        [System.Serializable]
        private class Spray {
            [field: SerializeField]
            public Vector2 Position { get; set; }

            [field: SerializeField]
            public float Rotation { get; set; }

            [field: SerializeField]
            public float Angle { get; set; }

            public Spray(Vector2 position, float rotation, float angle) {
                Position = position;
                Rotation = rotation;
                Angle = angle;
            }
        }
    }
}
