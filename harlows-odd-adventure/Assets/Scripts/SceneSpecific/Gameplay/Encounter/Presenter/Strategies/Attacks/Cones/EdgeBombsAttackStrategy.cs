using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "final-edge-bombs", menuName = "Project/Attacks/Cone/Edge Bombs")]
    public class EdgeBombsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private ConeBomb _coneBombPrefab;

        [Header("Bombs Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnLineDistance;

        [SerializeField, Min(0f)]
        private float _spawnLineLength;

        [Header("Bombs Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstBombSpawnDelaySeconds;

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

        [SerializeField, Min(0f)]
        private float _explosionBulletMovementSpeed;

        [Header("Visuals")]
        [SerializeField]
        private float _bombFadeInTimeSeconds;

        private WeightsFairnessSystem weightsFairnessSystem;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(SpawnBombsRoutine(cancellationToken));
        }

        private IEnumerator<Routine> SpawnBombsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBombSpawnDelaySeconds, cancellationToken);

            var extents = _spawnLineLength / 2f;
            var spawns = new (Vector2 start, Vector2 end, float rotation, System.Func<Bullet, bool> explosionCondition)[] {
                (    // Right
                    DodgeBox.RawPosition + new Vector2(_spawnLineDistance, extents),
                    DodgeBox.RawPosition + new Vector2(_spawnLineDistance, -extents),
                    90f,
                    (bullet) => bullet.RawPosition.x < DodgeBox.RawPosition.x - BoxSize.x / 2f 
                ), ( // Left 
                    DodgeBox.RawPosition + new Vector2(-_spawnLineDistance, extents),
                    DodgeBox.RawPosition + new Vector2(-_spawnLineDistance, -extents),
                    270f,
                   (bullet) => bullet.RawPosition.x > DodgeBox.RawPosition.x + BoxSize.x / 2f
                ), ( // Top
                    DodgeBox.RawPosition + new Vector2(extents, _spawnLineDistance), 
                    DodgeBox.RawPosition + new Vector2(-extents, _spawnLineDistance), 
                    180f,
                    (bullet) => bullet.RawPosition.y < DodgeBox.RawPosition.y - BoxSize.y / 2f
                ), ( // Bottom
                    DodgeBox.RawPosition + new Vector2(extents, -_spawnLineDistance), 
                    DodgeBox.RawPosition + new Vector2(-extents, -_spawnLineDistance), 
                    0f,
                    (bullet) => bullet.RawPosition.y > DodgeBox.RawPosition.y + BoxSize.y / 2f
                )
            };

            weightsFairnessSystem = new(spawns.Length, 0.5f);

            while (!cancellationToken.IsCancellationRequested) {
                var id = weightsFairnessSystem.GetRandomIdAndRecalculateWeights();
                var position = Vector2.Lerp(spawns[id].start, spawns[id].end, Random.value);

                var bullet = Instantiate(_coneBombPrefab, position, Quaternion.Euler(0f, 0f, spawns[id].rotation));
                bullet.transform.localScale = new Vector3(3f, 3f, 1f);

                Routine.Run(bullet.FadeInRoutine(_bombFadeInTimeSeconds, cancellationToken));

                var bomb = new BombMetadata(bullet, spawns[id].rotation, spawns[id].explosionCondition);

                Routine.Run(HandleBombRoutine(bomb, cancellationToken));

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

                bullets.Add(bullet);
            }

            metadata.Bomb.StopFlicker();
            Destroy(metadata.Bomb.gameObject);

            while (!cancellationToken.IsCancellationRequested) {
                foreach (var bullet in bullets) {
                    bullet.RawPosition3D += Time.deltaTime * _explosionBulletMovementSpeed * bullet.transform.up;
                }

                yield return Routine.NextFrame();
            }

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var extents = _spawnLineLength / 2f;

            Gizmos.color = Color.green;

            // Right
            Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(_spawnLineDistance, extents), dodgeBox.transform.position + new Vector3(_spawnLineDistance, -extents));

            // Left
            Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-_spawnLineDistance, extents), dodgeBox.transform.position + new Vector3(-_spawnLineDistance, -extents));

            // Top
            Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(extents, _spawnLineDistance), dodgeBox.transform.position + new Vector3(-extents, _spawnLineDistance));

            // Bottom
            Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(extents, -_spawnLineDistance), dodgeBox.transform.position + new Vector3(-extents, -_spawnLineDistance));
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
