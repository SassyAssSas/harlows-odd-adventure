using System.Collections.Generic;
using System.Threading;
using System;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class FoodSelectionMenu : Menu {
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private PlayerData _playerData;

        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private ButtonSelector _itemButtonSelector;

        [SerializeField]
        private ButtonSelector _actionSelector;

        [SerializeField]
        private ButtonSelector _feedCharacterSelector;

        private void Start() {
            UpdateContent();

            gameObject.SetActive(false);
        }

        public override void UpdateContent() {
            _itemButtonSelector.SetButtonsContent(
                sourceLength: _playerData.FoodItems.Count,
                bindItem: (id, button) => {
                    var name = _playerData.FoodItems[id].Item.ShortName;
                    var amount = _playerData.FoodItems[id].Amount > 1
                        ? $" (x{_playerData.FoodItems[id].Amount})"
                        : string.Empty;

                    ((TextboxTextButton)button).Text = $"{name}{amount}";
                }
            );
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            UpdateContent();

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

                yield return Routine.WaitForSubroutine(_actionSelector.SelectButtonRoutine(actionConfirmedSelection, actionSelectedButtonId, cancellationToken));

                if (!actionConfirmedSelection) {
                    continue;
                }

                yield return actionSelectedButtonId.Value switch {
                    0 => Routine.NextFrame(), // TEMP
                    1 => Routine.WaitForSubroutine(DisplayInfoRoutine(_playerData.FoodItems[itemSelectedButtonId.Value].Item, cancellationToken)),
                    2 => Routine.NextFrame(), // TEMP
                    _ => throw new NotImplementedException($"Unhandled button id: {actionSelectedButtonId.Value}")
                };
            }

            _actionSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> DisplayInfoRoutine(FoodItem foodItem, CancellationToken cancellationToken) {
            ParentMenu.Hide();
            Hide();

            var restores = new List<string>(2);

            if (foodItem.RestoreHealth > 0) {
                restores.Add($"{foodItem.RestoreHealth} HP");
            }

            if (foodItem.RestoreMana > 0) {
                restores.Add($"{foodItem.RestoreMana} MANA");
            }

            var text = $"* \"{foodItem.ShortName}\" - {string.Join(" and ", restores)}.\n" +
                   $"{foodItem.Description}";

            var line = new DialogueLine(
                text: text,
                playbackSpeed: 25
            );

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, true, cancellationToken));

            _textbox.Hide();

            ParentMenu.Show();
            Show();
        }
    }
}

