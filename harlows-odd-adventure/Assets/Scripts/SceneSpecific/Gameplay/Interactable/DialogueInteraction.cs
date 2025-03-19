using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class DialogueInteraction : MonoBehaviour, IInteractable {
        [Inject]
        private Textbox _textbox;

        [SerializeField]
        private Dialogue _dialogue;

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(
                _dialogue, cancellationToken));

            _textbox.Hide();
        }
    }
}
