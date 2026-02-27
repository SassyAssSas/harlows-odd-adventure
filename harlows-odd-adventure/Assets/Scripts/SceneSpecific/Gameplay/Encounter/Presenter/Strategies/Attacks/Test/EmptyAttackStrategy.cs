using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "empty-attack-strategy", menuName = "Project/Encounters/Attack/TEST/Empty")]
    public class EmptyAttackStrategy : AttackStrategy {
        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSeconds(1f, cancellationToken);
        }
    }
}
