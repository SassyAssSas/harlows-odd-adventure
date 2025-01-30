using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class DialogueInteraction : PixelPerfectMonobehaviour, IInteractable {
        [Inject]
        private Textbox _textbox;

        [SerializeField]
        private Dialogue _dialogue;

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_dialogue, cancellationToken));

            _textbox.Hide();
        }
    }
}
