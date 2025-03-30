using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;
using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    public class StageTrafficConeEncounterInteraction : EncounterInteraction<StageTrafficConeEncounterInteraction> {
        protected override IEnumerator<Routine> OnEncounterFinished(EncounterResult result, CancellationToken cancellationToken) {
            if (result != EncounterResult.Victory) {
                yield break;
            }

            gameObject.SetActive(false);

            yield return Routine.WaitForSeconds(0.2f);
        }
    }
}
