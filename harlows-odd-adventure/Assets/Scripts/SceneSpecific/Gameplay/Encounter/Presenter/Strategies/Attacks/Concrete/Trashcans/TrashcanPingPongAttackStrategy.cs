using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-ping-pong", menuName = "Project/Encounters/Attack/Trashcans/Ping Pong")]
    public class TrashcanPingPongAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private Bullet _trashcanLidPrefab;

        [Header("Delay")]
        [SerializeField, Min(0f)]
        private float _attackStartDelaySeconds;

        [Header("Trashcan Lids")]
        [SerializeField, Min(0f)]
        private float _lidsHorizontalDistance;

        [Header("Bullet Movement")]
        [SerializeField, Min(0f)]
        private float _bulletMinHorizontalMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMaxHorizontalMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMinVerticalMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletMaxVerticalMovementSpeed;

        [SerializeField]
        private Vector2 _bulletMargin;

        [Header("Bullet Rotation")]
        [SerializeField, Min(0f)]
        private float _bulletRotationSpeed;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBullet = 1;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _lidImpactMovementDistance;

        [SerializeField, Min(0f)]
        private float _lidImpactMovementTimeSeconds;

        private Bullet bullet;
        private Bullet _leftLid;
        private Bullet _rightLid;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            SpawnObjects();

            yield return Routine.WaitForSubroutine(HandleBulletMovementRoutine(cancellationToken));

            Destroy(_leftLid.gameObject);
            Destroy(_rightLid.gameObject);
            Destroy(bullet.gameObject);
        }

        private IEnumerator<Routine> HandleBulletMovementRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_attackStartDelaySeconds);

            var movementSpeed = new Vector2(
                Random.Range(_bulletMinHorizontalMovementSpeed, _bulletMaxHorizontalMovementSpeed),
                RandomEx.Sign * Random.Range(_bulletMinVerticalMovementSpeed, _bulletMaxVerticalMovementSpeed)
            );

            var areaSize = new Vector2(_lidsHorizontalDistance * 2, BoxSize.y) + _bulletMargin * 2;
            var offset = DodgeBox.RawPosition - areaSize / 2f;

            var travelledDistance = new Vector2(0f, areaSize.y / 2f);
            var previousDirection = new Vector2(1f, 1f);

            var rotationDirection = RandomEx.Sign;

            Routine.Run(LidHitRoutine(_leftLid, false, cancellationToken)); 
            Routine.Run(LidPrepareForBulletRoutine(_rightLid, offset.y + Mathf.PingPong(travelledDistance.y + areaSize.x * movementSpeed.y / movementSpeed.x, areaSize.y), cancellationToken));

            while (!cancellationToken.IsCancellationRequested) {
                travelledDistance += Time.deltaTime * movementSpeed;

                var position = offset + new Vector2(Mathf.PingPong(travelledDistance.x, areaSize.x), Mathf.PingPong(travelledDistance.y, areaSize.y));
                var delta = position - bullet.RawPosition;
                var direction = new Vector2(Mathf.Sign(delta.x), Mathf.Sign(delta.y));

                if (direction.y != previousDirection.y) {
                    rotationDirection = direction.x == direction.y ? -1f : 1f;
                }

                bullet.transform.eulerAngles += new Vector3(0f, 0f, Time.deltaTime * rotationDirection * _bulletRotationSpeed);
                bullet.RawPosition = position;

                if (direction.x != previousDirection.x) {
                    var (currentLid, nextLid) = direction.x > 0
                        ? (_leftLid, _rightLid)
                        : (_rightLid, _leftLid);

                    bullet.ResetTensionPoints();

                    Routine.Run(LidHitRoutine(currentLid, true, cancellationToken));
                    Routine.Run(LidPrepareForBulletRoutine(nextLid, offset.y + Mathf.PingPong(travelledDistance.y + areaSize.x * movementSpeed.y / movementSpeed.x, areaSize.y), cancellationToken));
                }

                previousDirection = direction;

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> LidHitRoutine(PixelPerfectMonobehaviour lid, bool backwards, CancellationToken cancellationToken) {
            var startPosition = lid.RawPosition.x;
            var sign = backwards ? Mathf.Sign(lid.RawPosition.x) : -Mathf.Sign(lid.RawPosition.x);
            var targetPosition = startPosition + sign * _lidImpactMovementDistance;

            yield return Routine.DoOverTime(_lidImpactMovementTimeSeconds, cancellationToken, (t) => {
                lid.RawPosition = lid.RawPosition.But(x: Mathf.Lerp(startPosition, targetPosition, Easing.InOutSine(t)));
            });

            yield return Routine.DoOverTime(_lidImpactMovementTimeSeconds, cancellationToken, (t) => {
                lid.RawPosition = lid.RawPosition.But(x: Mathf.Lerp(targetPosition, startPosition, Easing.InOutSine(t)));
            });
        }

        private IEnumerator<Routine> LidPrepareForBulletRoutine(PixelPerfectMonobehaviour lid, float verticalPosition, CancellationToken cancellationToken) {
            var startPosition = lid.RawPosition.y;

            yield return Routine.DoOverTime(0.25f, cancellationToken, (t) => {
                lid.RawPosition = lid.RawPosition.But(y: Mathf.Lerp(startPosition, verticalPosition, t));
            });
        }

        private void SpawnObjects() {
            var position = DodgeBox.RawPosition + new Vector2(-_lidsHorizontalDistance - _bulletMargin.x, 0f);

            bullet = Instantiate(_bulletPrefab, position, new());
            bullet.SetLocalScale(2);
            bullet.SortingOrder = 9;
            bullet.TensionPoints = _tensionPointsPerBullet;

            _leftLid = Instantiate(_trashcanLidPrefab, DodgeBox.RawPosition + new Vector2(-_lidsHorizontalDistance, 0f), Quaternion.Euler(0f, 0f, -90f));
            _leftLid.SortingOrder = 10;

            _rightLid = Instantiate(_trashcanLidPrefab, DodgeBox.RawPosition + new Vector2(_lidsHorizontalDistance, 0f), Quaternion.Euler(0f, 0f, 90f));
            _rightLid.SortingOrder = 10;
        }


        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var markerSize = new Vector3(0.25f, 0.25f);

            var leftX = dodgeBox.transform.position.x - _lidsHorizontalDistance;
            var rightX = dodgeBox.transform.position.x + _lidsHorizontalDistance;

            Gizmos.color = Color.purple;
            Gizmos.DrawCube(new Vector3(leftX, dodgeBox.transform.position.y), markerSize);
            Gizmos.DrawCube(new Vector3(rightX, dodgeBox.transform.position.y), markerSize);

            var areaSize = new Vector2(_lidsHorizontalDistance * 2, BoxSize.y) + _bulletMargin * 2;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(dodgeBox.transform.position, areaSize);
        }
    }
}
