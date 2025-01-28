using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class ShopInteraction : PixelPerfectMonobehaviour, IInteractable {
        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private Dialogue _greetingDialogue;

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            _textbox.Show();    

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_greetingDialogue, cancellationToken));

            _textbox.Hide();
            /*
            while (!cancellationToken.IsCancellationRequested) {
                if (input.Player.X.WasPerformedThisFrame()) {
                    
                }

                yield return Routine.NextFrame();
            }*/
        }
    }
}
