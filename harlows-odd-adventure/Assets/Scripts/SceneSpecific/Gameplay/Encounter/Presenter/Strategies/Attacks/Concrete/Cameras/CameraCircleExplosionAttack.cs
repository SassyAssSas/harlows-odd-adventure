using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-test", menuName = "Project/Encounters/Attack/Cameras/Test")]
    public class CameraCircleExplosionAttack : TimedAttackStrategy {
        [SerializeField]
        private RecordSign _recordSignPrefab;

        [SerializeField]
        private CrossBomb _crossBombPrefab;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            var recordSign = Instantiate(_recordSignPrefab);
            recordSign.MoveToDodgeBoxCorner(DodgeBox.RawPosition, BoxSize);
            recordSign.Flicker(cancellationToken);

            var bomb = Instantiate(_crossBombPrefab, DodgeBox.RawPosition + new Vector2(0f, 3f), new());
            bomb.Initialize(AudioPlayer);
            bomb.Alpha = 0f;

            yield return Routine.Sequence()
                                .WaitForSubroutine(bomb.FadeInRoutine(0.5f))
                                .WaitForSubroutine(bomb.FlickerAndExplodeRoutine(5, cancellationToken, false))
                                .Build();
        }
    }
}
