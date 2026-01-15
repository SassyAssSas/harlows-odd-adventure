using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;
using Violoncello.Harlow.Global.UI;
using Violoncello.Harlow.Gameplay.Shop;

namespace Violoncello.Harlow.Gameplay {
    public class ShopInteraction : PixelPerfectMonobehaviour, IInteractable {
        [SerializeField]
        private ShopConfig _shopConfig;

        [SerializeField]
        private Dialogue[] _greetingDialogues;

        private Textbox _textbox;
        private ShopMenu _shopMenu;
        private Cover _cover;
        private PartyManager _partyManager;

        [Inject]
        private void Construct(Textbox textbox, ShopMenu shopMenu, Cover cover, PartyManager partyManager) {
            _textbox = textbox;
            _shopMenu = shopMenu;
            _cover = cover;
            _partyManager = partyManager;
        }

        public IEnumerator<Routine> PerformInteractionRoutine(Player player, CancellationToken cancellationToken = default) {
            _textbox.Show();

            var id = Random.Range(0, _greetingDialogues.Length);

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_greetingDialogues[id], cancellationToken));

            _textbox.Hide();

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));

            var camera = Camera.main;
            camera.enabled = false;

            yield return Routine.WaitForSubroutine(_shopMenu.OpenRoutine(_shopConfig, cancellationToken));

            camera.enabled = true;

            _partyManager.WarpToPlayer();

            yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.5f));
        }
    }
}
