using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-lids-presses-spam", menuName = "Project/Encounters/Attack/Trashcans/Lids Presses Spam")]
    public class TrashcanPressSpamAttackStrategy : AttackStrategy {
        [SerializeField]
        private TrashcanLidPress _trashcanLidPressPrefab;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _spawnDelaySeconds;

        [Header("Press Properties")]
        [SerializeField, Min(0f)]
        private float _lidsDistance;

        [SerializeField, Min(0f)]
        private float _warningTimeSeconds;

        [SerializeField, Min(0f)]
        private float _lidsStayCompressedTimeSeconds;

        [SerializeField, Min(0f)]
        private float _lidsFadeInTimeSeconds;

        [SerializeField, Min(0f)]
        private float _lidsFadeOutTimeSeconds;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(SpawnBulletsRoutine(cancellationToken));
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSpawnDelaySeconds, cancellationToken);

            var position = DodgeBox.RoundPosition + new Vector2(0f, 20f);

            while (!cancellationToken.IsCancellationRequested) {
                var press = Instantiate(_trashcanLidPressPrefab, position, new());

                Routine.Run(HandlePressRoutine(press, cancellationToken));

                yield return Routine.WaitForSeconds(_spawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandlePressRoutine(TrashcanLidPress press, CancellationToken cancellationToken) {
            press.Distance = _lidsDistance;
            press.SetRawPositionAndRotation(Soul.RawPosition, RandomEx.Angle);

            yield return Routine.WaitForSubroutine(press.FadeInRoutine(_lidsFadeInTimeSeconds, cancellationToken));

            yield return Routine.WaitForSubroutine(press.PressRoutine(_lidsDistance, _warningTimeSeconds, cancellationToken));

            yield return Routine.WaitForSeconds(_lidsStayCompressedTimeSeconds, cancellationToken);

            yield return Routine.WaitForSubroutine(press.FadeOutRoutine(_lidsFadeOutTimeSeconds, cancellationToken));

            Destroy(press.gameObject);
        }
    }
}
