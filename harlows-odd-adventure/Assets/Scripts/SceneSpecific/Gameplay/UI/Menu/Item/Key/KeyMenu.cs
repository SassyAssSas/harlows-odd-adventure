using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class KeyMenu : Menu {
        [Inject]
        private Textbox _textbox;

        [Inject]
        private SessionModel _playerData;

        [SerializeField]
        private ListButtonSelector _itemButtonSelector;

        [SerializeField]
        private ListButtonSelector _actionButtonSelector;

        private bool inPreviewMode;

        public override void UpdateContent() {
            _itemButtonSelector.SetButtonsContent(
                sourceLength: _playerData.KeyItems.Count,
                bindItem: (id, button) => {
                    var name = _playerData.KeyItems[id].Item.ShortName;
                    var amount = _playerData.KeyItems[id].Amount > 1
                        ? $"(x{_playerData.KeyItems[id].Amount})"
                        : string.Empty;

                    ((LabelValueButton)button).SetTextAndValue(name, amount);
                }
            );
        }

        public override void EnablePreview() {
            if (inPreviewMode) {
                return;
            }

            inPreviewMode = true;

            UpdateContent();

            _itemButtonSelector.ShowPreview();
            _itemButtonSelector.gameObject.SetActive(true);
        }

        public override void DisablePreview() {
            if (!inPreviewMode) {
                return;
            }

            inPreviewMode = false;

            _itemButtonSelector.Show();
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

                yield return Routine.WaitForSubroutine(_itemButtonSelector.SelectButtonRoutine(
                    confirmedSelection: itemConfirmedSelection,
                    selectedContentId: itemSelectedButtonId,
                    cancellationToken: cancellationToken,
                    keepButtonSelectedOnConfirm: true
                ));

                if (!itemConfirmedSelection) {
                    break;
                }

                var actionConfirmedSelection = new HeapContainer<bool>();
                var actionSelectedButtonId = new HeapContainer<int>();

                var actionBlockSelectionCondition = new Func<int, bool>((id) => id == 2); // Block drop

                yield return Routine.WaitForSubroutine(_actionButtonSelector.SelectButtonRoutine(
                    confirmedSelection: actionConfirmedSelection,
                    selectedContentId: actionSelectedButtonId,
                    cancellationToken:cancellationToken, 
                    blockSelectionCondition: actionBlockSelectionCondition
                ));
               
                if (!actionConfirmedSelection) {
                    continue;
                }

                yield return actionSelectedButtonId.Value switch {
                    0 => Routine.WaitForSubroutine(DisplayDialogueLineRoutine(_playerData.KeyItems[itemSelectedButtonId.Value].Item.UseDialogueLine, cancellationToken, true)),
                    1 => Routine.WaitForSubroutine(DisplayDialogueLineRoutine(_playerData.KeyItems[itemSelectedButtonId.Value].Item.Description, cancellationToken, false)),
                    _ => throw new NotImplementedException($"Unhandled button id: {actionSelectedButtonId.Value}")
                };
            }

            _itemButtonSelector.gameObject.SetActive(false);
            _actionButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> DisplayDialogueLineRoutine(DialogueLine line, CancellationToken cancellationToken, bool adjustBackgroundMusicVolume) {
            ParentMenu.Hide();
            Hide();

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, cancellationToken, adjustBackgroundMusicVolume));

            _textbox.Hide();

            ParentMenu.Show();
            Show();
        }
    }
}
