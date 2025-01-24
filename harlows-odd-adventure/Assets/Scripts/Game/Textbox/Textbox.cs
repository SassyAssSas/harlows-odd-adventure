using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class Textbox : MonoBehaviour {
        [SerializeField]
        private TextboxText _textboxText;

        [SerializeField]
        private TextboxButtons _textboxButtons;

        public void Show() {
            gameObject.SetActive(true);
        }

        public void Hide() {
            gameObject.SetActive(false);
        }

        public IEnumerator<Routine> PlayDialogue(Dialogue dialogue, CancellationToken cancellationToken = default) {
            yield return new Routine(_textboxText.PlayDialogueRoutine(dialogue, cancellationToken));
        }

        public IEnumerator<Routine> DisplayLineRoutine(DialogueLine line, bool awaitInput, CancellationToken cancellationToken = default) {
            yield return new Routine(_textboxText.DisplayDialogueLineRoutine(line, awaitInput, cancellationToken));
        }

        public IEnumerator<Routine> SelectButtonRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<Vector2Int> selectedId, PageMode pageMode, CancellationToken cancellationToken = default, params TextboxPage[] pages) {
            yield return new Routine(_textboxButtons.SelectButtonRoutine(confirmedSelection, selectedId, pageMode, cancellationToken, pages));
        }
    }
}