using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class ShopInteraction : PixelPerfectMonobehaviour, IInteractable {
        [Inject]
        private Textbox _textbox;

        [SerializeField]
        private ShopMenu _shopMenu;

        [SerializeField]
        private Dialogue[] _greetingDialogues;

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            _textbox.Show();

            var id = Random.Range(0, _greetingDialogues.Length);

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_greetingDialogues[id], cancellationToken));

            _textbox.Hide();

            yield return Routine.WaitForSubroutine(_shopMenu.BrowseRoutine(cancellationToken));
        }
    }
}
