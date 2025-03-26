using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "EmptyAttackStrategy", menuName = "Project/Attacks/Empty")]
    public class EmptyAttackStrategy : AttackStrategy {
        public override IEnumerator<Routine> PerformAttackRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSeconds(1f, cancellationToken);
        }
    }
}
