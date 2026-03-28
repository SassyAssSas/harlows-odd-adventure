using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gamma-edge-bombs", menuName = "Project/Encounters/Attack/Traffic Cones/GAMMA/Edge Bombs")]
    public class EdgeBombsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private ConeBomb _coneBombPrefab;

        [SerializeField]
        private WarningArea _warningAreaPrefab;

        [SerializeField, Min(0)]
        private int _bombsAmount;

        [Header("Bombs Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnLineDistance;

        [SerializeField, Min(0f)]
        private float _spawnLineLength;

        [Header("Bombs Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstBombSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _bombSpawnAfterWarningDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _bombSpawnDelaySeconds;

        [Header("Bomb Properties")]
        [SerializeField, Min(0f)]
        private float _bombInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bombMaxMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bombMovementAcceleration;

        [Header("Explosion")]
        [SerializeField, Min(1)]
        private int _bulletsPerExplosion;

        [SerializeField, Min(0f)]
        private float _explosionAngle;

        [Header("Bullet Properties")]
        [SerializeField, Min(0f)]
        private float _explosionBulletInitialMovementSpeed;

        [SerializeField, Min(0f)]
        private float _explosionBulletMaxMovementSpeed;

        [SerializeField, Min(0f)]
        private float _explosionBulletMovementSpeedAcceleration;

        [Header("Warnings")]
        [SerializeField, Min(0f)]
        private float _warningLongSideLength;

        [SerializeField, Min(0f)]
        private float _warningShortSideLength;

        [SerializeField, Min(0.001f)]
        private float _warningTimeSeconds;

        [Header("Visuals")]
        [SerializeField]
        private float _bombFadeInTimeSeconds;

        [SerializeField]
        private float _bulletFadeInTimeSeconds;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _explosionSound;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSpawnLinesGizmos;

        [SerializeField]
        private bool _drawWarningGizmos;

        private WeightsFairnessSystem weightsFairnessSystem;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(SpawnBombsRoutine(cancellationToken));
        }

        private IEnumerator<Routine> SpawnBombsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBombSpawnDelaySeconds, cancellationToken);

            var extents = _spawnLineLength / 2f;
            var spawns = new (Vector2 start, Vector2 end, float rotation, System.Func<Bullet, bool> explosionCondition, bool isHorizontal)[] {
                (    // Right
                    DodgeBox.RawPosition + new Vector2(_spawnLineDistance, extents),
                    DodgeBox.RawPosition + new Vector2(_spawnLineDistance, -extents),
                    90f,
                    (bullet) => bullet.RawPosition.x < DodgeBox.RawPosition.x - BoxSize.x / 2f,
                    true
                ), ( // Left 
                    DodgeBox.RawPosition + new Vector2(-_spawnLineDistance, extents),
                    DodgeBox.RawPosition + new Vector2(-_spawnLineDistance, -extents),
                    270f,
                   (bullet) => bullet.RawPosition.x > DodgeBox.RawPosition.x + BoxSize.x / 2f,
                   true
                ), ( // Top
                    DodgeBox.RawPosition + new Vector2(extents, _spawnLineDistance), 
                    DodgeBox.RawPosition + new Vector2(-extents, _spawnLineDistance), 
                    180f,
                    (bullet) => bullet.RawPosition.y < DodgeBox.RawPosition.y - BoxSize.y / 2f,
                    false
                ), ( // Bottom
                    DodgeBox.RawPosition + new Vector2(extents, -_spawnLineDistance), 
                    DodgeBox.RawPosition + new Vector2(-extents, -_spawnLineDistance), 
                    0f,
                    (bullet) => bullet.RawPosition.y > DodgeBox.RawPosition.y + BoxSize.y / 2f,
                    false
                )
            };

            weightsFairnessSystem = new(spawns.Length, 0.65f);

            for (int i = 0; i < _bombsAmount && !cancellationToken.IsCancellationRequested; i++) {
                var id = weightsFairnessSystem.GetRandomIdAndRecalculateWeights();

                var bulletSpawnPosition = Vector2.Lerp(spawns[id].start, spawns[id].end, Random.value);

                var warningPosition = spawns[id].isHorizontal
                    ? new Vector2(DodgeBox.RawPosition.x, bulletSpawnPosition.y)
                    : new Vector2(bulletSpawnPosition.x, DodgeBox.RawPosition.y);

                var warningSize = spawns[id].isHorizontal
                    ? new Vector2(_warningShortSideLength, _warningLongSideLength)
                    : new Vector2(_warningLongSideLength, _warningShortSideLength);

                yield return Routine.WaitForSubroutine(ShowWarningRoutine(warningPosition, warningSize, cancellationToken));
                yield return Routine.WaitForSeconds(_bombSpawnAfterWarningDelaySeconds, cancellationToken);
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                var bullet = Instantiate(_coneBombPrefab, bulletSpawnPosition, Quaternion.Euler(0f, 0f, spawns[id].rotation));
                bullet.transform.localScale = new Vector3(3f, 3f, 1f);

                Routine.Run(bullet.FadeInRoutine(_bombFadeInTimeSeconds, cancellationToken));

                var metadata = new BombMetadata(bullet, spawns[id].rotation, spawns[id].explosionCondition);

                Routine.Run(HandleBombRoutine(metadata, cancellationToken));

                yield return Routine.WaitForSeconds(_bombSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBombRoutine(BombMetadata metadata, CancellationToken cancellationToken) {
            metadata.Bomb.StartFlicker();

            var speed = _bombInitialMovementSpeed;

            while (!cancellationToken.IsCancellationRequested) {
                speed += Time.deltaTime * _bombMovementAcceleration;
                if (speed > _bombMaxMovementSpeed) {
                    speed = _bombMaxMovementSpeed;
                }

                metadata.Bomb.RawPosition3D += Time.deltaTime * speed * metadata.Bomb.transform.up;

                if (metadata.ExplosionCondition.Invoke(metadata.Bomb)) {
                    break;
                }

                yield return Routine.NextFrame();
            }

            var startRotation = metadata.Rotation - _explosionAngle / 2f - 180f;
            var angleStep = _bulletsPerExplosion == 1
                ? _explosionAngle / 2f
                : _explosionAngle / (_bulletsPerExplosion - 1);

            var bullets = new List<Bullet>();

            for (int i = 0; i < _bulletsPerExplosion; i++) {
                var bullet = Instantiate(_bulletPrefab, metadata.Bomb.RawPosition, Quaternion.Euler(0f, 0f, startRotation + angleStep * i));
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                bullet.FadeIn(_bulletFadeInTimeSeconds, cancellationToken);

                bullets.Add(bullet);
            }

            metadata.Bomb.StopFlicker();
            Destroy(metadata.Bomb.gameObject);

            if (!cancellationToken.IsCancellationRequested) {
                AudioPlayer.PlayOneShot(_explosionSound.Name);
            }

            var cameraBounds = Camera.main.GetBounds(Vector2.one);
            var movementSpeed = _explosionBulletInitialMovementSpeed;

            while (bullets.Count > 0 && !cancellationToken.IsCancellationRequested) {
                movementSpeed += Time.deltaTime * _explosionBulletMovementSpeedAcceleration;
                if (movementSpeed > _explosionBulletMaxMovementSpeed) {
                    movementSpeed = _explosionBulletMaxMovementSpeed;
                }

                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition3D += Time.deltaTime * movementSpeed * bullet.transform.up;

                    if (!cameraBounds.Contains(bullet.RawPosition)) {
                        bullets.RemoveAt(i);
                        Destroy(bullet.gameObject);
                    }
                }

                yield return Routine.NextFrame();
            }

            bullets.ClearAndDestroyMonoBehaviourGameObjects();
        }

        private IEnumerator<Routine> ShowWarningRoutine(Vector2 position, Vector2 size, CancellationToken cancellationToken) {
            var warning = Instantiate(_warningAreaPrefab, position, new());
            warning.Initialize(AudioPlayer);

            warning.Size = size;

            yield return Routine.WaitForSubroutine(warning.FlickerForSecondsAndDestroyRoutine(_warningTimeSeconds, cancellationToken));
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (_drawSpawnLinesGizmos) {
                Gizmos.color = Color.green;
                var extents = _spawnLineLength / 2f;

                // Right
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(_spawnLineDistance, extents), dodgeBox.transform.position + new Vector3(_spawnLineDistance, -extents));
                // Left
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-_spawnLineDistance, extents), dodgeBox.transform.position + new Vector3(-_spawnLineDistance, -extents));
                // Top
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(extents, _spawnLineDistance), dodgeBox.transform.position + new Vector3(-extents, _spawnLineDistance));
                // Bottom
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(extents, -_spawnLineDistance), dodgeBox.transform.position + new Vector3(-extents, -_spawnLineDistance));
            }

            if (_drawWarningGizmos) {
                Gizmos.color = Color.orange;

                Gizmos.DrawWireCube(dodgeBox.transform.position, new Vector3(_warningShortSideLength, _warningLongSideLength));
                Gizmos.DrawWireCube(dodgeBox.transform.position, new Vector3(_warningLongSideLength, _warningShortSideLength));
            }
        }

        private class BombMetadata {
            public ConeBomb Bomb { get; }

            public float Rotation { get; set; }
            public System.Func<ConeBomb, bool> ExplosionCondition { get; set; }

            public BombMetadata(ConeBomb bullet, float rotation, System.Func<ConeBomb, bool> explosionCondition) {
                Bomb = bullet;
                Rotation = rotation;
                ExplosionCondition = explosionCondition;
            }
        }
    }
}
