using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.LostWorld {
    public class GasterDoorTrigger : Trigger {
        [SerializeField]
        private GasterDoor _gasterDoor;

        protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
            Routine.Run(_gasterDoor.PerformRoutine(cancellationToken));
            gameObject.SetActive(false);

            yield break;
        }
    }
}
