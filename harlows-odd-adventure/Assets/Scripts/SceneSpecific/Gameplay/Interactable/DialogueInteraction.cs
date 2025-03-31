using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using System;

namespace Violoncello.Harlow.Gameplay {
    public class DialogueInteraction : MonoBehaviour, IInteractable {
        [SerializeField]
        private Dialogue _dialogue;

        private Textbox _textbox;

        public event Action<DialogueInteraction> Performed;

        [Inject]
        private void Construct(Textbox textbox) {
            _textbox = textbox;
        }

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(
                _dialogue, cancellationToken));

            _textbox.Hide();

            Performed?.Invoke(this);
        }
    }
}
