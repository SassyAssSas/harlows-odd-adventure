using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class CameraEncounterInteraction : EncounterInteraction<CameraEncounterInteraction> {
        protected override IEnumerator<Routine> OnEncounterFinished(EncounterResult result, CancellationToken cancellationToken) {
            if (result == EncounterResult.Victory) {
                gameObject.SetActive(false);
            }        
       
            yield break;
        }
    }
}
