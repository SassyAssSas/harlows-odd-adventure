using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "sides-attack-strategy", menuName = "Project/Attacks/Cone/Sides")]
    public class SidesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private float _spawnAreaDistance;

        [SerializeField]
        private float _spawnAreaWidth;

        [SerializeField]
        private float _spawnAreaHeight;

        [SerializeField]
        private float _minBulletSpawnDelaySeconds;

        [SerializeField]
        private float _maxBulletSpawnDelaySeconds;

        [SerializeField]
        private float _bulletMovementSpeed;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _spreadRowsAmount;

        private List<Bullet> bullets;
        private float[] rowsWeights;

        protected override void OnValidate() {
            base.OnValidate();

            if (_minBulletSpawnDelaySeconds < 0) {
                _minBulletSpawnDelaySeconds = 0.001f;
            }

            if (_maxBulletSpawnDelaySeconds < _minBulletSpawnDelaySeconds) {
                _maxBulletSpawnDelaySeconds = _minBulletSpawnDelaySeconds;
            }
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();
            rowsWeights = new float[_spreadRowsAmount];
            System.Array.Fill(rowsWeights, 1f / _spreadRowsAmount);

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
            var firstBullet = true;
            var rightSide = Random.Range(0, 2) == 0;

            while (!cancellationToken.IsCancellationRequested) {
                if (firstBullet) {
                    
                }

                var offset = rightSide ? _spawnAreaDistance : -_spawnAreaDistance;
                var bounds = new Bounds(DodgeBox.RawPosition + new Vector2(offset, 0f), new Vector3(_spawnAreaWidth, _spawnAreaHeight));

                var position = bounds.RandomPosition();
                var rotation = Quaternion.Euler(0f, 0f, rightSide ? 90f : -90f);

                var bullet = Instantiate(_bulletPrefab, position, rotation);
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                bullets.Add(bullet);

                rightSide = !rightSide;

                yield return Routine.WaitForSeconds(Random.Range(_minBulletSpawnDelaySeconds, _maxBulletSpawnDelaySeconds), cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var bullet in bullets) {
                    bullet.RawPosition3D += _bulletMovementSpeed * Time.deltaTime * bullet.transform.up;
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            // Draw rows 
            Gizmos.color = Color.yellow;

            var step = _spawnAreaHeight / _spreadRowsAmount;
            var fromX = dodgeBox.transform.position.x - _spawnAreaDistance + _spawnAreaWidth / 2;
            var toX = dodgeBox.transform.position.x + _spawnAreaDistance - _spawnAreaWidth / 2;
            var startY = dodgeBox.transform.position.y - _spawnAreaHeight / 2;

            for (int i = 0; i < _spreadRowsAmount + 1; i++) {
                var y = startY + step * i;

                Gizmos.DrawLine(new Vector3(fromX, y), new Vector3(toX, y));
            }

            // Draw spawn areas
            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(_spawnAreaDistance, 0f), new Vector3(_spawnAreaWidth, _spawnAreaHeight));
            Gizmos.DrawWireCube(dodgeBox.transform.position + new Vector3(-_spawnAreaDistance, 0f), new Vector3(_spawnAreaWidth, _spawnAreaHeight));
        }
    }
}
