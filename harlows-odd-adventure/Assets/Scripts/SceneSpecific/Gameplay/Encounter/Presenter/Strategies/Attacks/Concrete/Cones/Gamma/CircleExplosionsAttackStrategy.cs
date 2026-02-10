using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "gamma-circle-explosions", menuName = "Project/Encounters/Attack/Traffic Cones/GAMMA/Circle Explosions", order = 3)]
    public class CircleExplosionsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private BulletBox _boxPrefab;

        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private int _bulletsPerCircle;

        [SerializeField]
        private int _bulletMovementSpeed;

        [SerializeField]
        private int _boxMovementSpeed;

        [SerializeField]
        private Bounds[] _bounds;

        [Header("Delay")]
        [SerializeField]
        private float _minBombSpawnDelay;

        [SerializeField]
        private float _maxBombSpawnDelay;

        [Header("Lifetime")]
        [SerializeField]
        private float _bulletLifeTimeSeconds;

        protected override void OnValidate() {
            base.OnValidate();

            if (_minBombSpawnDelay < 0) {
                _minBombSpawnDelay = 0.001f;
            }

            if (_maxBombSpawnDelay < _minBombSpawnDelay) {
                _maxBombSpawnDelay = _minBombSpawnDelay;
            }

            _bounds ??= System.Array.Empty<Bounds>();
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var bounds in _bounds) {
                    Routine.Run(SpawnBoxRoutine(DodgeBox.RawPosition + bounds.RandomPosition(), cancellationToken));

                    yield return Routine.WaitForSeconds(Random.Range(_minBombSpawnDelay, _maxBombSpawnDelay), cancellationToken);
                }
            }
        }

        private IEnumerator<Routine> SpawnBoxRoutine(Vector2 position, CancellationToken cancellationToken) {
            var box = Instantiate(_boxPrefab, position.But(y: position.y + 12f), new());
            box.Initialize(AudioPlayer);

            yield return Routine.WaitForSubroutine(MoveAndExplodeBoxRoutine(box, position.y, cancellationToken));

            var bullets = new List<Bullet>(_bulletsPerCircle);

            var angleStep = 360f / _bulletsPerCircle;

            for (int i = 0; i < _bulletsPerCircle; i++) {
                var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, angleStep * i));
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                bullets.Add(bullet);
            }

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _bulletLifeTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _bulletLifeTimeSeconds)
                    : 1f;

                foreach (var bullet in bullets) {
                    bullet.RawPosition3D += _bulletMovementSpeed * Time.deltaTime * bullet.transform.up;
                }

                yield return Routine.NextFrame();
            }

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }
        }

        private IEnumerator<Routine> MoveAndExplodeBoxRoutine(BulletBox box, float targetY, CancellationToken cancellationToken) {
            Routine.Run(box.FlickerRoutine(cancellationToken));

            var direction = Mathf.Sign(targetY - box.RawPosition.y);
            
            while (!Mathf.Approximately(box.RoundPosition.y, targetY) && !cancellationToken.IsCancellationRequested) {
                var deltaY = _boxMovementSpeed * direction * Time.deltaTime;

                if (box.RawPosition.y < targetY == box.RawPosition.y + deltaY < targetY) {
                    box.RawPosition = box.RawPosition.But(y: box.RawPosition.y + deltaY);
                }
                else {
                    box.RawPosition = box.RawPosition.But(y: targetY);
                    break;
                }

                yield return Routine.NextFrame();
            }

            if (!cancellationToken.IsCancellationRequested) {
                Routine.Run(box.ExplodeAndDestroySelfRoutine(cancellationToken));
            }
            else {
                Destroy(box.gameObject);
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            foreach (var b in _bounds) {
                Gizmos.DrawWireCube(dodgeBox.transform.position + b.center, b.size);
            }
        }
    }
}
