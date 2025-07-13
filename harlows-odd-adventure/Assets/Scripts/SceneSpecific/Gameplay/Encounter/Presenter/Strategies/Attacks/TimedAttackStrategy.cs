using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class TimedAttackStrategy : AttackStrategy {
        [field: SerializeField, Min(0f)]
        protected float AttackTimeSeconds { get; private set; } = 6f;

        protected sealed override IEnumerator<Routine> OnPerformAttack(CancellationToken cancellationToken) {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(OnPerformTimedAttackRoutine(cts.Token));

            yield return Routine.WaitForSeconds(AttackTimeSeconds);

            cts.Cancel();
            cts.Dispose();
        }

        protected abstract IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken);
    }
}
