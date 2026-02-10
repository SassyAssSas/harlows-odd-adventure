using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-pour-trash", menuName = "Project/Encounters/Attack/Trashcans/Pour Trash")]
    public class TrashcanPourTrashAttackStrategy : TimedAttackStrategy {
        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            throw new System.NotImplementedException();
        }
    }
}
