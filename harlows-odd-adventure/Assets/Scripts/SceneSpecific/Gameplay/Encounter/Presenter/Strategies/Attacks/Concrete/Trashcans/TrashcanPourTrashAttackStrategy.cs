using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Profiling.Memory.Experimental;
using Violoncello.Extensions;
using Violoncello.Routines;
using static UnityEditor.PlayerSettings;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-pour-trash", menuName = "Project/Encounters/Attack/Trashcans/Pour Trash")]
    public class TrashcanPourTrashAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private PixelPerfectMonobehaviour _trashcanPrefab;

        [Header("Spawn Area")]
        [SerializeField, Min(0f)]
        private float _bulletSpawnLineVerticalDistance;

        [SerializeField, Min(0f)]
        private float _bulletSpawnLineWidth;

        [SerializeField, Min(0f)]
        private float _bulletSpreadLineWidth;

        [SerializeField, Min(0f)]
        private float _bulletSpawnMaxVerticalOffset;

        [SerializeField, Min(0f)]
        private float _bulletDespawnLineVerticalDistance;

        [Header("Spawn Properties")]
        [SerializeField, Min(2)]
        private int _bulletsPerLayer;

        [SerializeField, Min(2)]
        private int _layersAmount;

        [SerializeField]
        private float _layerSpawnDelaySeconds;

        [Header("Bullets Properties")]
        [SerializeField, Min(0f)]
        private float _bulletMinInitialFallSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMaxInitialFallSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMinFallSpeedAcceleration;

        [SerializeField, Min(0f)]
        private float _bulletMaxFallSpeedAcceleration;

        [SerializeField, Min(0f)]
        private float _maxBulletFallSpeed;

        [SerializeField, Min(0f)]
        private float _bulletsSpreadTimeSeconds;

        [Header("Trashcan")]
        [SerializeField]
        private Vector2 _trashcanTopPosition;

        [SerializeField]
        private Vector2 _trashcanBottomPosition;

        [SerializeField, Min(0.001f)]
        private float _trashcanFirstMoveDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _trashcanMoveUpTimeSeconds;

        [SerializeField, Min(0.001f)]
        private float _trashcanStayUpTimeSeconds;

        [SerializeField, Min(0.001f)]
        private float _trashcanMoveDownTimeSeconds;

        [Header("Visuals")]
        [SerializeField]
        private float _bulletFadeInTimeSeconds;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSpawnLineGizmos = true;

        [SerializeField]
        private bool _drawDespawnLineGizmos = true;

        [SerializeField]
        private bool _drawTrashcanMovementGizmos = true;

        private DistanceFairnessSystem _fairness;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            _fairness = new(_bulletsPerLayer, 2);

            yield return Routine.WaitForAll(
                SpawnBulletsRoutine(cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            var trashcanTopPosition = DodgeBox.RawPosition + _trashcanTopPosition;
            var trashcanBottomPosition = DodgeBox.RawPosition + _trashcanBottomPosition;

            var trashcan = Instantiate(_trashcanPrefab, trashcanTopPosition, Quaternion.Euler(0f, 0f, 180f));
            trashcan.SetLocalScale(2);

            yield return Routine.WaitForSeconds(_trashcanFirstMoveDelaySeconds, cancellationToken);

            var spawnLineStart = DodgeBox.RawPosition + new Vector2(-_bulletSpawnLineWidth / 2f, _bulletSpawnLineVerticalDistance);
            var spawnLineStep = _bulletsPerLayer != 1
                ? new Vector2(_bulletSpawnLineWidth / (_bulletsPerLayer - 1), 0f)
                : Vector2.zero;

            var spreadLineStart = DodgeBox.RawPosition.x - _bulletSpreadLineWidth / 2f;
            var spreadLineStep = _bulletsPerLayer != 1
                ? _bulletSpreadLineWidth / (_bulletsPerLayer - 1)
                : 0f;

            var previousSkipId = 2;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.DoOverTime(_trashcanMoveDownTimeSeconds, cancellationToken, (t) => { // Move Down
                    trashcan.RawPosition = Vector2.LerpUnclamped(trashcanTopPosition, trashcanBottomPosition, Easing.InOutCubic(t));
                });

                for (int i = 0; i < _layersAmount; i++) {
                    var skipId = _fairness.GetRandomAroundId(previousSkipId);
                    if (skipId == -1) {
                        Debug.LogWarning("No avaliable fair indexes. Falling back to random.");
                        skipId = Random.Range(0, _bulletsPerLayer);
                    }

                    var t = _layersAmount != 1 ? (float)i / (_layersAmount - 1) : 0f;

                    var acceleration = Mathf.Lerp(_bulletMaxFallSpeedAcceleration, _bulletMinFallSpeedAcceleration, t);
                    var initialSpeed = Mathf.Lerp(_bulletMaxInitialFallSpeed, _bulletMinInitialFallSpeed, t);

                    for (int j = 0; j < _bulletsPerLayer; j++) {
                        if (j == skipId) {
                            continue;
                        }

                        var spawnPosition = spawnLineStart + spawnLineStep * j + new Vector2(0f, Random.Range(-_bulletSpawnMaxVerticalOffset, _bulletSpawnMaxVerticalOffset));
                        var spreadHorizontalPosition = spreadLineStart + spreadLineStep * j;

                        var bullet = Instantiate(_bulletPrefab, spawnPosition, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
                        bullet.SetLocalScale(1.25f);

                        Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));
                        Routine.Run(HandleBulletFallingRoutine(bullet, initialSpeed, acceleration, cancellationToken));
                        Routine.Run(HandleBulletSpreadRoutine(bullet, spreadHorizontalPosition, cancellationToken));
                    }

                    previousSkipId = skipId;

                    yield return Routine.WaitForSeconds(_layerSpawnDelaySeconds, cancellationToken);
                }
                
                yield return Routine.DoOverTime(_trashcanMoveUpTimeSeconds, cancellationToken, (t) => { // Move Up
                    trashcan.RawPosition = Vector2.LerpUnclamped(trashcanBottomPosition, trashcanTopPosition, Easing.InOutSine(t));
                });

                yield return Routine.WaitForSeconds(_trashcanStayUpTimeSeconds, cancellationToken);
            }

            Destroy(trashcan.gameObject);
        }

        private IEnumerator<Routine> HandleBulletFallingRoutine(Bullet bullet, float initialSpeed, float acceleration, CancellationToken cancellationToken) {
            var speed = -initialSpeed;

            while (!cancellationToken.IsCancellationRequested) {
                speed -= Time.deltaTime * acceleration;
                if (speed < -_maxBulletFallSpeed) {
                    speed = -_maxBulletFallSpeed;
                }

                bullet.RawPosition += new Vector2(0f, Time.deltaTime * speed);

                if (bullet.RawPosition.y < DodgeBox.RawPosition.y - _bulletDespawnLineVerticalDistance) {
                    break;
                }

                yield return Routine.NextFrame();
            }

            Destroy(bullet.gameObject);
        }

        private IEnumerator<Routine> HandleBulletSpreadRoutine(Bullet bullet, float targetX, CancellationToken cancellationToken) {
            var startX = bullet.RawPosition.x;    

            yield return Routine.DoOverTime(_bulletsSpreadTimeSeconds, cancellationToken, (t) => {
                bullet.RawPosition = bullet.RawPosition.But(x: Mathf.Lerp(startX, targetX, t));
            });
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var markerSize = new Vector2(0.25f, 0.25f);

            if (_drawTrashcanMovementGizmos) {
                var topPosition = (Vector2)dodgeBox.transform.position + _trashcanTopPosition;
                var bottomPosition = (Vector2)dodgeBox.transform.position + _trashcanBottomPosition;

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(topPosition, bottomPosition);

                Gizmos.color = Color.yellow;
                Gizmos.DrawCube(topPosition, markerSize);

                Gizmos.color = Color.green;
                Gizmos.DrawCube(bottomPosition, markerSize);
            }

            if (_drawSpawnLineGizmos) {
                Gizmos.color = Color.green;
                var from = dodgeBox.transform.position + new Vector3(-_bulletSpawnLineWidth / 2f, _bulletSpawnLineVerticalDistance);
                var to = dodgeBox.transform.position + new Vector3(_bulletSpawnLineWidth / 2f, _bulletSpawnLineVerticalDistance);

                Gizmos.DrawLine(from, to);
            }

            if (_drawDespawnLineGizmos) {
                Gizmos.color = Color.red;
                var from = dodgeBox.transform.position + new Vector3(-_bulletSpawnLineWidth / 2f, -_bulletDespawnLineVerticalDistance);
                var to = dodgeBox.transform.position + new Vector3(_bulletSpawnLineWidth / 2f, -_bulletDespawnLineVerticalDistance);

                Gizmos.DrawLine(from, to);
            }

            if (true) {
                var spawnLineStart = dodgeBox.transform.position + new Vector3(-_bulletSpawnLineWidth / 2f, _bulletSpawnLineVerticalDistance);
                var spawnLineStep = _bulletsPerLayer != 1
                    ? new Vector3(_bulletSpawnLineWidth / (_bulletsPerLayer - 1), 0f)
                    : Vector3.zero;

                var spreadLineStart = dodgeBox.transform.position + new Vector3(-_bulletSpreadLineWidth / 2f, _bulletSpawnLineVerticalDistance - 1f);
                var spreadLineStep = _bulletsPerLayer != 1
                    ? new Vector3(_bulletSpreadLineWidth / (_bulletsPerLayer - 1), 0f)
                    : Vector3.zero;

                for (int i = 0; i < _bulletsPerLayer; i++) {
                    var spawnPosition = spawnLineStart + spawnLineStep * i;
                    var spreadPosition = spreadLineStart + spreadLineStep * i;

                    Gizmos.color = Color.yellow;
                    Gizmos.DrawLine(spawnPosition, spreadPosition);
                    Gizmos.DrawLine(spreadPosition, spreadPosition.But(y: dodgeBox.transform.position.y - BoxSize.y / 2f));

                    Gizmos.color = Color.green;
                    Gizmos.DrawCube(spawnPosition, markerSize);
                    Gizmos.DrawCube(spreadPosition, markerSize);
                }
            }
        }

        private class BulletMetadata {
            public Bullet Bullet { get; }
            public Vector2 Velocity { get; set; }
            public float RotationSpeed { get; set; }
            public float Acceleration { get; set; }

            public BulletMetadata(Bullet bullet, Vector2 velocity, float rotationSpeed, float acceleration) {
                Bullet = bullet;
                Velocity = velocity;
                RotationSpeed = rotationSpeed;
                Acceleration = acceleration;
            }

            public void Destroy() {
                Object.Destroy(Bullet.gameObject);
            }
        }
    }
}
