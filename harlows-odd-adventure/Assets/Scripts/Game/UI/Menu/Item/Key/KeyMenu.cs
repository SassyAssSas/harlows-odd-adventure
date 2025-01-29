using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class KeyMenu : Menu {
        [SerializeField]
        private PlayerData _playerData;

        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private ButtonSelector _itemButtonSelector;

        [SerializeField]
        private ButtonSelector _actionButtonSelector;

        private bool inPreviewMode;

        public override void UpdateContent() {
            _itemButtonSelector.SetButtonsContent(
                sourceLength: _playerData.KeyItems.Count,
                bindItem: (id, button) => {
                    var name = _playerData.KeyItems[id].Item.ShortName;
                    var amount = _playerData.KeyItems[id].Amount > 1
                        ? $"(x{_playerData.KeyItems[id].Amount})"
                        : string.Empty;

                    ((TextButton)button).Text = $"{name} {amount}";
                }
            );
        }

        public override void EnablePreview() {
            if (inPreviewMode) {
                return;
            }

            inPreviewMode = true;

            UpdateContent();

            _itemButtonSelector.EnablePreview();
            _itemButtonSelector.gameObject.SetActive(true);
        }

        public override void DisablePreview() {
            if (!inPreviewMode) {
                return;
            }

            inPreviewMode = false;

            _itemButtonSelector.DisablePreview();
            _itemButtonSelector.gameObject.SetActive(false);
        }
        
        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            UpdateContent();

            DisablePreview();

            _itemButtonSelector.gameObject.SetActive(true);
            _actionButtonSelector.gameObject.SetActive(true);

            var itemConfirmedSelection = new HeapContainer<bool>();
            var itemSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(_itemButtonSelector.SelectButtonRoutine(itemConfirmedSelection, itemSelectedButtonId, cancellationToken));

                if (!itemConfirmedSelection) {
                    break;
                }

                var actionConfirmedSelection = new HeapContainer<bool>();
                var actionSelectedButtonId = new HeapContainer<int>();

                var actionBlockSelectionCondition = new Func<int, bool>((id) => id == 2); // Block drop

                yield return Routine.WaitForSubroutine(_actionButtonSelector.SelectButtonRoutine(actionConfirmedSelection, actionSelectedButtonId, cancellationToken, blockSelectionCondition: actionBlockSelectionCondition));

                if (!actionConfirmedSelection) {
                    continue;
                }

                yield return actionSelectedButtonId.Value switch {
                    0 => Routine.WaitForSubroutine(DisplayDialogueLineRoutine(_playerData.KeyItems[itemSelectedButtonId.Value].Item.UseDialogueLine, cancellationToken)),
                    1 => Routine.WaitForSubroutine(DisplayInfoRoutine(_playerData.KeyItems[itemSelectedButtonId.Value].Item, cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled button id: {actionSelectedButtonId.Value}")
                };
            }

            _itemButtonSelector.gameObject.SetActive(false);
            _actionButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> DisplayInfoRoutine(KeyItem keyItem, CancellationToken cancellationToken) {
            var line = new DialogueLine(
                text: keyItem.Description,
                playbackSpeed: 25
            );

            yield return Routine.WaitForSubroutine(DisplayDialogueLineRoutine(line, cancellationToken));
        }

        private IEnumerator<Routine> DisplayDialogueLineRoutine(DialogueLine line, CancellationToken cancellationToken) {
            ParentMenu.Hide();
            Hide();

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, true, cancellationToken));

            _textbox.Hide();

            ParentMenu.Show();
            Show();
        }
    }
}
