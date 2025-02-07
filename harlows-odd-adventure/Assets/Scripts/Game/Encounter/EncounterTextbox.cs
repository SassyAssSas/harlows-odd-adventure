using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class EncounterTextbox : Textbox {
        [SerializeField]
        private EncounterTarget _encounterTarget;
        public EncounterTarget EncounterTarget => _encounterTarget;

        public IEnumerator<Routine> ChangeWidthRoutine(CancellationToken cancellationToken) {
            

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();
            }
        }
    }
}
