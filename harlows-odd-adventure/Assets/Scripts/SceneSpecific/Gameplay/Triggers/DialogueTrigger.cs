using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class DialogueTrigger : Trigger {
        [SerializeField]
        private Dialogue _dialogue;

        [SerializeField]
        private float _preDialogueDelayTimeSeconds;

        private Textbox _textbox;

        [Inject]
        private void Construct(Textbox textbox) {
            _textbox = textbox;
        }

        protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.WaitForSeconds(_preDialogueDelayTimeSeconds);

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_dialogue, cancellationToken));

            _textbox.Hide();
        }
    }
}
