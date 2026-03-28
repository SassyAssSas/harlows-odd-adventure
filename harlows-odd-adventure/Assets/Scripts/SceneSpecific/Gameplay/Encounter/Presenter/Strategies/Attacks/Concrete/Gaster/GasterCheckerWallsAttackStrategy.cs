using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-checker-walls", menuName = "Project/Encounters/Attack/Gaster/Checker Walls")]
    public class GasterCheckerWallsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawning")]
        [SerializeField, Min(0f)]
        private float _wallSpawnHorizontalDistance;

        [SerializeField, Min(0f)]
        private float _wallSpawnVerticalDistance;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _minSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _maxSpawnDelaySeconds;

        [Header("Walls Movement")]
        [SerializeField, Min(0f)]
        private float _wallMinVerticalMovementSpeed;

        [SerializeField, Min(0f)]
        private float _wallMaxVerticalMovementSpeed;

        [SerializeField, Min(0f)]
        private float _wallHorizontalMovementSpeed;

        [Header("Wall Properties")]
        [SerializeField, Min(0f)]
        private int _wallBulletsAmount;

        [SerializeField, Min(0f)]
        private float _wallBulletsDistance;

        [SerializeField, Min(0f)]
        private float _wallDespawnHorizontalDistance;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                SpawnWallsRoutine(cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnWallsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSpawnDelaySeconds, cancellationToken);

            var weights = new WeightsFairnessSystem(2, 0.3f);

            var sideSign = RandomEx.Sign;

            while (!cancellationToken.IsCancellationRequested) {
                var startPosition = DodgeBox.RoundPosition + new Vector2(sideSign * _wallSpawnHorizontalDistance, _wallSpawnVerticalDistance - (_wallBulletsAmount - 1) * _wallBulletsDistance / 2f);

                var verticalMovementSign = weights.GetRandomIdAndRecalculateWeights() == 0 ? 1f : -1f;
                var velocity = new Vector2(-sideSign * _wallHorizontalMovementSpeed, verticalMovementSign * Random.Range(_wallMinVerticalMovementSpeed, _wallMaxVerticalMovementSpeed));
                var bullets = new List<Bullet>(_wallBulletsAmount);

                for (int i = 0; i < _wallBulletsAmount; i++) {
                    var position = startPosition + new Vector2(0f, _wallBulletsDistance * i);
                    var rotation = verticalMovementSign == 1f
                        ? new Quaternion()
                        : Quaternion.Euler(0f, 0f, 180f);

                    var bullet = Instantiate(_bulletPrefab, position, rotation);
                    bullet.SetLocalScale(2);
                    bullet.Type = BulletType.Blue;
                    
                    bullets.Add(bullet);
                }

                var wall = new Wall(bullets, velocity);

                Routine.Run(HandleWallRoutine(wall, cancellationToken));

                sideSign = -sideSign;

                yield return Routine.WaitForSeconds(Random.Range(_minSpawnDelaySeconds, _maxSpawnDelaySeconds), cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleWallRoutine(Wall wall, CancellationToken cancellationToken) {
            var middle = DodgeBox.RoundPosition.y + _wallSpawnVerticalDistance;
            var maxVerticalDistance = (_wallBulletsAmount - 1) * _wallBulletsDistance / 2f;
            var step = maxVerticalDistance * 2 + _wallBulletsDistance;

            var despawn = false;

            while (!despawn && !cancellationToken.IsCancellationRequested) {
                var verticalDirection = Mathf.Sign(wall.Velocity.y);
                
                foreach (var bullet in wall.Bullets) {
                    bullet.RawPosition += Time.deltaTime * wall.Velocity;

                    despawn = Mathf.Abs(DodgeBox.RawPosition.x - bullet.RawPosition.x) > _wallDespawnHorizontalDistance;
                    if (despawn) {
                        break;
                    }

                    if (wall.Velocity.y > 0 && bullet.RawPosition.y > middle + maxVerticalDistance || wall.Velocity.y < 0 && bullet.RawPosition.y < middle - maxVerticalDistance) {
                        bullet.RawPosition += new Vector2(0f, -verticalDirection * step);
                    }
                }
                
                yield return Routine.NextFrame();
            }

            wall.Dispose();
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(-_wallSpawnHorizontalDistance, _wallSpawnVerticalDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(_wallSpawnHorizontalDistance, _wallSpawnVerticalDistance));


            Gizmos.color = Color.red;
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(-_wallDespawnHorizontalDistance, 0f));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(_wallDespawnHorizontalDistance, 0f));
        }

        private class Wall : System.IDisposable {
            public List<Bullet> Bullets { get; }

            public Vector2 Velocity { get; set; }

            public Wall(List<Bullet> bullets, Vector2 velocity) {
                Bullets = bullets;
                Velocity = velocity;
            }

            public void Dispose() {
                Bullets.ClearAndDestroyMonoBehaviourGameObjects();
            }
        }
    }
}
