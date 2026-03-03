using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-lids-press-and-flying-balls", menuName = "Project/Encounters/Attack/Trashcans/Lids Press and Flying Balls")]
    public class TrashcanLidsPressAndFlyingBallsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _trashBulletPrefab;

        [SerializeField]
        private Bullet _trashcanLidBulletPrefab;

        [SerializeField]
        private WarningRay _warningRayPrefab;

        [SerializeField]
        private TrashcanLidPress _trashcanLidPress;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _trashcanLidsSpawnVerticalDistance;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstTrashcanLidsSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _trashcanLidsSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _firstBallSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _ballsSpawnDelaySeconds;

        [Header("Trashcan Lids Press")]
        [SerializeField, Min(0f)]
        private float _trashcanLidsHorizontalDistance;

        [SerializeField, Min(0f)]
        private float _pressFallSpeed;

        [SerializeField, Min(0f)]
        private float _pressWarningTimeSeconds;

        [SerializeField, Min(0f)]
        private float _pressRestSpreadTimeSeconds;

        [SerializeField, Min(0f)]
        private float _pressRestPressedTimeSeconds;

        private List<Ball> balls;
        private List<TrashcanLidPress> presses;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            balls = new();
            presses = new();

            yield return Routine.WaitForAll(
                SpawnBallsRoutine(cancellationToken),
                SpawnTrashcanLidsRoutine(cancellationToken),
                HandleBallsRoutine(cancellationToken)
            );

            foreach (var ball in balls) {
                Destroy(ball.Bullet.gameObject);
            }
            balls.Clear();

            foreach (var press in presses) {
                Destroy(press.gameObject);
            }
            presses.Clear();
        }

        private IEnumerator<Routine> SpawnBallsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBallSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                
                
                yield return Routine.WaitForSeconds(_ballsSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnTrashcanLidsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstTrashcanLidsSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                var position = DodgeBox.RawPosition + new Vector2(0f, _trashcanLidsSpawnVerticalDistance);

                var press = Instantiate(_trashcanLidPress, position, new());
                press.Distance = _trashcanLidsHorizontalDistance;

                presses.Add(press);

                Routine.Run(HandleTrashcanLidsPressRoutine(press, cancellationToken));

                yield return Routine.WaitForSeconds(_trashcanLidsSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBallsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var ball in balls) {

                }
                
                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> HandleTrashcanLidsPressRoutine(TrashcanLidPress press, CancellationToken cancellationToken) {
            Routine.Run(MovePressDownRoutine(press, cancellationToken));

            press.FadeIn(0.5f, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSeconds(_pressRestSpreadTimeSeconds, cancellationToken);

                yield return Routine.WaitForSubroutine(press.PressAndSpreadRoutine(_trashcanLidsHorizontalDistance, _pressWarningTimeSeconds, _pressRestPressedTimeSeconds, cancellationToken));
            }
        }

        private IEnumerator<Routine> MovePressDownRoutine(TrashcanLidPress press, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                press.RawPosition += new Vector2(0f, Time.deltaTime * -_pressFallSpeed);

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;

            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(_trashcanLidsHorizontalDistance / 2f, _trashcanLidsSpawnVerticalDistance));
            GizmosEx.DrawMarker(dodgeBox.transform.position + new Vector3(-_trashcanLidsHorizontalDistance / 2f, _trashcanLidsSpawnVerticalDistance));
        }

        private class Ball {
            public Bullet Bullet { get; }
            
            public Vector2 Velocity { get; set; }

            public Ball(Bullet bullet, Vector2 velocity) {
                Bullet = bullet;
                Velocity = velocity;
            }
        }
    }
}
