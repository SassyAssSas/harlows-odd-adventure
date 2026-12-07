using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "omega-unstable-crosses", menuName = "Project/Encounters/Attack/Traffic Cones/OMEGA/Unstable Crosses", order = 4)]
    public class OmegaUnstableCrossesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Areas")]
        [SerializeField]
        private Vector2 _spawnAreaDistance;

        [SerializeField]
        private Vector2 _spawnAreaSize;

        [Header("Spawn Delays")]
        [SerializeField]
        private float _firstCrossSpawnDelaySeconds;

        [SerializeField]
        private float _crossSpawnDelaySeconds;

        [Header("Cross Properties")]
        [SerializeField, Min(1)]
        private int _bulletsPerCross;

        [SerializeField, Min(1)]
        private int _crossLayers;

        [SerializeField, Min(0f)]
        private float _crossRadius;
        
        [SerializeField, Min(0f)]
        private float _layerExplosionDelaySeconds;

        [Header("Bullet Properties")]
        [SerializeField, Min(0f)]
        private float _maxBulletSize;

        [SerializeField, Min(0f)]
        private float _minBulletSize;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(SpawnCrossesRoutine(cancellationToken));
        }

        private IEnumerator<Routine> SpawnCrossesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstCrossSpawnDelaySeconds, cancellationToken);

            var sign = RandomEx.Sign;
            var angleStep = 360f / _bulletsPerCross;

            while (!cancellationToken.IsCancellationRequested) {
                var crossAngle = RandomEx.Angle;
                Vector3 crossPosition = RandomEx.GetPositionWithinBounds(DodgeBox.RawPosition + new Vector2(sign * _spawnAreaDistance.x, _spawnAreaDistance.y), _spawnAreaSize);

                for (int i = 0; i < _crossLayers; i++) {
                    var size = Mathf.Lerp(_maxBulletSize, _minBulletSize, (i + 1f) / _bulletsPerCross);

                    var bullets = new List<Bullet>(_bulletsPerCross);
                    
                    for (int j = 0; j < _bulletsPerCross; j++) {
                        var rotation = Quaternion.Euler(0f, 0f, crossAngle + angleStep * j);
                        var position = crossPosition + rotation * new Vector3(0f, _crossRadius);
                        
                        var bullet = Instantiate(_bulletPrefab, position, rotation);
                        bullet.SetLocalScale(size);
                        bullet.SortingOrder -= i;

                        bullets.Add(bullet);
                    }

                    var cross = new Cross(bullets, crossPosition, crossAngle);

                    Routine.Run(HandleCrossRoutine(cross, _layerExplosionDelaySeconds * i, cancellationToken));
                }

                sign = -sign;

                yield return Routine.WaitForSeconds(_crossSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleCrossRoutine(Cross cross, float explosionDelaySeconds, CancellationToken cancellationToken) {
            yield break;
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_spawnAreaDistance.x, _spawnAreaDistance.y), _spawnAreaSize);
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_spawnAreaDistance.x, _spawnAreaDistance.y), _spawnAreaSize);
        }

        private class Cross {
            private List<Bullet> Bullets { get; }

            private Vector2 Position { get; set; }
            private float Angle { get; set; }

            public Cross(List<Bullet> bullets, Vector2 position, float angle) {
                Bullets = bullets;
                Position = position;
                Angle = angle;
            }
        }
    }
}
