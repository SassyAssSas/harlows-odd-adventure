using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-ping-pong", menuName = "Project/Encounters/Attack/Trashcans/Ping Pong")]
    public class TrashcanPingPongAttackStrategy : TimedAttackStrategy {
        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            throw new System.NotImplementedException();
        }
    }
}
