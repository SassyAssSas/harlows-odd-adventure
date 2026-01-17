using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "empty-timed-attack-strategy", menuName = "Project/Attacks/Timed Empty")]
    public class EmptyTimedAttackStrategy : TimedAttackStrategy {
        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield break;
        }
    }
}
