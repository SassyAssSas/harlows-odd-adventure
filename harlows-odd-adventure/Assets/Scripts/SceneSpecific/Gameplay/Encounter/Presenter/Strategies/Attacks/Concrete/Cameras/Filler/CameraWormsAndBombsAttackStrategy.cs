using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-worms", menuName = "Project/Encounters/Attack/Cameras/Worms")]
    public class CameraWormsAndBombsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _boxPrefab;

        [Header("Spawning")]
        [SerializeField, Min(0f)]
        private float _spawnLineDistance;

        [SerializeField, Min(0f)]
        private float _spawnLineLength;

        [SerializeField, Min(2)]
        private int _wormsAmount;

        [Header("Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstWormSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _wormSpawnDelaySeconds;

        [Header("Worms Structure")]
        [SerializeField, Min(0f)]
        private float _boxMaxScale;

        [SerializeField, Min(0f)]
        private float _boxMinScale;

        [SerializeField, Min(0f)]
        private float _boxesPerWorm;

        [SerializeField, Min(0f)]
        private float _boxesAngleOffset;

        [SerializeField, Min(0f)]
        private float _wormBoxesSpawnDelaySeconds;

        [Header("Boxes Movement")]
        [SerializeField, Min(0f)]
        private float _wormWaitingRotationSpeed;

        [SerializeField, Min(0f)]
        private float _wormAttackingRotationSpeed;

        [SerializeField, Min(0f)]
        private float _wormSpawnAnimationTimeSeconds;

        [SerializeField, Min(0f)]
        private float _wormSpawnAnimationEasingIntensity;

        [SerializeField, Min(0f)]
        private float _wormRestTimeSeconds;

        [SerializeField, Min(0f)]
        private float _wormChargeDistance;

        [SerializeField, Min(0f)]
        private float _wormAttackDelaySeconds;

        [SerializeField, Min(0f)]
        private float _wormChargeTimeSeconds;

        [SerializeField, Min(0f)]
        private float _wormMoveThroughTimeSeconds;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBullet = 1;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(SpawnWormsRoutine(cancellationToken));
        }

        private IEnumerator<Routine> SpawnWormsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstWormSpawnDelaySeconds, cancellationToken);

            var step = _spawnLineLength / (_wormsAmount - 1);
            var ids = Enumerable.Range(1, _wormsAmount).ToList();
            Shuffle(ids);

            for (int i = 0; i < _wormsAmount; i++) {
                var sign = RandomEx.Sign;

                var position = DodgeBox.RoundPosition + new Vector2(sign * _spawnLineDistance, _spawnLineLength / 2f - step * i);
                var angle = RandomEx.Angle;

                for (int j = 0; j < _boxesPerWorm; j++) {
                    var scale = Mathf.Lerp(_boxMaxScale, _boxMinScale, j / (_boxesPerWorm - 1f));

                    var bullet = Instantiate(_boxPrefab, position, Quaternion.Euler(0f, 0f, angle + _boxesAngleOffset * j));
                    bullet.SetLocalScale(scale);
                    bullet.TensionPoints = _tensionPointsPerBullet;

                    bullet.Alpha = 0f;
                    bullet.SortingOrder -= j;

                    var box = new Box(bullet, sign);

                    Routine.Run(HandleBoxRoutine(box, scale, _wormAttackDelaySeconds * ids[i] - _wormSpawnDelaySeconds * i + _wormBoxesSpawnDelaySeconds * j, cancellationToken));
                }

                yield return Routine.WaitForSeconds(_wormSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBoxRoutine(Box box, float scale, float firstAttackDelaySeconds, CancellationToken cancellationToken) {
            var rotationSpeed = _wormWaitingRotationSpeed * RandomEx.Sign;

            yield return Routine.DoOverTime(_wormSpawnAnimationTimeSeconds, cancellationToken, (t) => {
                box.Bullet.Alpha = Easing.OutSine(t);
                box.Bullet.SetLocalScale(Mathf.LerpUnclamped(scale * 0.25f, scale, Easing.OutBack(t, _wormSpawnAnimationEasingIntensity)));

                RotateBox(box, rotationSpeed);
            });

            yield return Routine.DoOverTime(firstAttackDelaySeconds, cancellationToken, (t) => {
                RotateBox(box, rotationSpeed);
            });

            while (!cancellationToken.IsCancellationRequested) {
                var startPosition = box.Bullet.RawPosition;
                var targetPosition = box.Bullet.RawPosition + new Vector2(box.Sign * _wormChargeDistance, 0f);

                yield return Routine.DoOverTime(_wormChargeTimeSeconds, cancellationToken, (t) => {
                    rotationSpeed = Mathf.Lerp(_wormWaitingRotationSpeed, _wormAttackingRotationSpeed, t);
                    box.Bullet.RawPosition = Vector2.Lerp(startPosition, targetPosition, Easing.InOutSine(t));

                    RotateBox(box, rotationSpeed);
                });

                startPosition = box.Bullet.RawPosition;
                targetPosition = new Vector2(DodgeBox.RoundPosition.x - box.Sign * (_spawnLineDistance + _wormChargeDistance), box.Bullet.RawPosition.y);

                yield return Routine.DoOverTime(_wormMoveThroughTimeSeconds, cancellationToken, (t) => {
                    box.Bullet.RawPosition = Vector2.Lerp(startPosition, targetPosition, Easing.InOutSine(t));

                    RotateBox(box, rotationSpeed);
                });

                startPosition = box.Bullet.RawPosition;
                targetPosition = new Vector2(DodgeBox.RoundPosition.x - box.Sign * _spawnLineDistance, box.Bullet.RawPosition.y);

                yield return Routine.DoOverTime(_wormChargeTimeSeconds, cancellationToken, (t) => {
                    rotationSpeed = Mathf.Lerp(_wormAttackingRotationSpeed, _wormWaitingRotationSpeed, t);
                    box.Bullet.RawPosition = Vector2.Lerp(startPosition, targetPosition, Easing.InOutSine(t));

                    RotateBox(box, rotationSpeed);
                });

                box.Sign = -box.Sign;

                yield return Routine.DoOverTime(_wormRestTimeSeconds, cancellationToken, (t) => {
                    RotateBox(box, rotationSpeed);
                });
            }

            Destroy(box.Bullet.gameObject);
        }

        private void RotateBox(Box box, float rotationSpeed) {
            var angle = box.Bullet.transform.eulerAngles.z + Time.deltaTime * rotationSpeed;
            box.Bullet.SetRotationAngle(angle);
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var markerSize = new Vector2(0.25f, 0.25f);

            var min = dodgeBox.transform.position + new Vector3(-_spawnLineDistance, -_spawnLineLength / 2f);
            var max = dodgeBox.transform.position + new Vector3(_spawnLineDistance, _spawnLineLength / 2f);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(new Vector3(min.x, min.y), new Vector3(min.x, max.y));
            Gizmos.DrawLine(new Vector3(max.x, min.y), new Vector3(max.x, max.y));

            var step = _spawnLineLength / (_wormsAmount - 1);
            for (int i = 0; i < _wormsAmount; i++) {
                Gizmos.DrawCube(new Vector3(min.x, min.y + step * i), markerSize);
                Gizmos.DrawCube(new Vector3(max.x, min.y + step * i), markerSize);
            }
        }

        private void Shuffle<T>(List<T> list) {
            int n = list.Count;

            while (n > 1) {
                int k = Random.Range(0, n);
                n--;
                (list[n], list[k]) = (list[k], list[n]);
            }
        }

        private class Box {
            public Bullet Bullet { get; }
            public float Sign { get; set; }

            public Box(Bullet bullet, float sign) {
                Bullet = bullet;
                Sign = sign;
            }
        }
    }
}
