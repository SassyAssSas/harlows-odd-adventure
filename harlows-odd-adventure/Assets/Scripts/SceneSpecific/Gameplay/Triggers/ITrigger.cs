using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Trigger : MonoBehaviour {
        public event Action<Trigger> OnPerformComplete; 

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSubroutine(OnPerformRoutine(cancellationToken));

            OnPerformComplete?.Invoke(this);
        }

        protected abstract IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken);
    }
}
