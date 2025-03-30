using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class DialogueTrigger : MonoBehaviour, ITrigger {
        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            yield break;
        }   
    }
}
