using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    public class StaticCreditsPage : CreditsPage {
        [SerializeField]
        private float _showTimeSeconds = 3f;

        protected override IEnumerator<Routine> OnShowRoutine(CancellationToken cancellationToken) {    
            yield return Routine.WaitForSeconds(_showTimeSeconds);
        }
    }
}
