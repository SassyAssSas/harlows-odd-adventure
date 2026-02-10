using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "spirals", menuName = "Project/Encounters/Attack/DISCARDED/Spirals")]
    public class SpiralsAttackStrategy : TimedAttackStrategy { // TODO: Rework. This makes me dizzy
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField, Min(0.001f)]
        private float _bulletSpawnDelaySeconds;

        [SerializeField]
        private int _armsAmount;

        [SerializeField]
        private float _bulletSpreadSpeed;

        [SerializeField]
        private float _bulletRotationSpeed;

        [SerializeField]
        private float _spawnerRotationSpeed;

        [SerializeField]
        private Vector3 spiralCenter = new Vector3(0f, 2f);

        private List<BulletMetadata> bullets;

        private float spawnerRotation;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();
            
            yield return Routine.WaitForAll(
                Routine.Run(SpawnBulletsRoutine(cancellationToken)),
                Routine.Run(HandleBulletsMovementRoutine(cancellationToken)),
                Routine.Run(HandleSpawnerRotationRoutine(cancellationToken))
            );

            foreach (var metadata in bullets) {
                Destroy(metadata.Bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            var angleStep = 360f / _armsAmount;

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < _armsAmount; i++) {
                    var angle = angleStep * i + spawnerRotation;

                    var bullet = Instantiate(_bulletPrefab, DodgeBox.RawPosition3D + spiralCenter, Quaternion.Euler(0f, 0f, angle));
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                    var metadata = new BulletMetadata(bullet, 0f, 0f, angle);

                    bullets.Add(metadata);
                }

                yield return Routine.WaitForSeconds(_bulletSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleSpawnerRotationRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                spawnerRotation += Time.deltaTime * _spawnerRotationSpeed;
                spawnerRotation %= 360f;

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var metadata in bullets) {
                    var delta = Quaternion.Euler(0f, 0f, metadata.Angle + metadata.StartAngle) * new Vector2(0f, metadata.Distance);

                    metadata.Bullet.RawPosition = DodgeBox.RawPosition3D + spiralCenter + delta;
                    metadata.Bullet.transform.up = delta;

                    metadata.Distance += Time.deltaTime * _bulletSpreadSpeed;
                    metadata.Angle += Time.deltaTime * _bulletRotationSpeed;
                }
                
                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.purple;
            Gizmos.DrawCube(dodgeBox.transform.position + spiralCenter, new(0.25f, 0.25f));
        }

        private class BulletMetadata {
            public Bullet Bullet { get; }
            public float Distance { get; set; }
            public float Angle { get; set; }
            public float StartAngle { get; set; }

            public BulletMetadata(Bullet bullet, float distance, float angle, float startAngle) {
                Bullet = bullet;
                Distance = distance;
                Angle = angle;
                StartAngle = startAngle;
            }
        }
    }
}
