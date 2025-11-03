using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class CameraEncounterInteraction : EncounterInteraction<CameraEncounterInteraction> {
        [SerializeField]
        private DialogueLine _postBattleDialogueLine;

        protected override IEnumerator<Routine> OnEncounterFinished(EncounterResult result, CancellationToken cancellationToken) {
            if (result == EncounterResult.Victory) {
                gameObject.SetActive(false);
            }

            yield return Routine.WaitForSeconds(0.75f);

            Textbox.Show();

            yield return Routine.WaitForSubroutine(Textbox.DisplayLineRoutine(_postBattleDialogueLine, cancellationToken));

            Textbox.Hide();

            yield break;
        }
    }
}
