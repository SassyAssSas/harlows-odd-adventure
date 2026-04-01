using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class SansStageStealInteraction : MonoBehaviour, IInteractable {
        [SerializeField]
        private Dialogue _firstInteractionDialogue;

        [SerializeField]
        private Dialogue _stealingDialogue;

        [SerializeField]
        private Dialogue _postFirstInteractionDialogue;

        [SerializeField]
        private KeyItem _item;

        [SerializeField]
        private SoundConfig _textSfx;

        [field: SerializeField]
        public bool Interacted { get; set; }

        private SessionModel _sessionModel;
        private Textbox _textbox;
        private Cover _cover;

        public event Action<SansStageStealInteraction> ItemStolen;

        [Inject]
        private void Construct(SessionModel sessionModel, Textbox textbox, Cover cover) {
            _textbox = textbox;
            _cover = cover;
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> PerformInteractionRoutine(Player player, CancellationToken cancellationToken = default) {
            if (!Interacted) {
                yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_firstInteractionDialogue, cancellationToken));

                yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));

                yield return Routine.WaitForSeconds(1f);

                yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_stealingDialogue, cancellationToken));

                var line = new DialogueLine(new TextLine($"* (You found <color=#FFFF00>{_item.Name}</color>.)", 25, textSfx: _textSfx));

                _sessionModel.KeyItems.Add(_item, 1);

                yield return Routine.WaitForSubroutine(ShowDialogueLineRoutine(line, cancellationToken));

                yield return Routine.WaitForSeconds(0.5f);

                yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.5f));

                Interacted = true;

                ItemStolen?.Invoke(this);
            }
            else {
                yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_postFirstInteractionDialogue, cancellationToken));
            }
        }

        private IEnumerator<Routine> ShowDialogueRoutine(Dialogue dialogue, CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(dialogue, cancellationToken));

            _textbox.Hide();

            ItemStolen?.Invoke(this);
        }

        private IEnumerator<Routine> ShowDialogueLineRoutine(DialogueLine dialogueLine, CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(dialogueLine, cancellationToken));

            _textbox.Hide();

            ItemStolen?.Invoke(this);
        }
    }
}
