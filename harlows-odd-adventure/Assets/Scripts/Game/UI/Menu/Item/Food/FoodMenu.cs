using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class FoodMenu : Menu {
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

        private bool inPreviewMode;

        private void Start() {
            _feedCharacterSelector.gameObject.SetActive(false);
        }

        public override void UpdateContent() {
            UpdateFoodItemsButtonsContent();
            UpdateFeedCharactersButtonsContent();
        }

        public override void EnablePreview() {
            if (inPreviewMode) {
                return;
            }

            inPreviewMode = true;

            UpdateFoodItemsButtonsContent();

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
            DisablePreview();

            _itemButtonSelector.gameObject.SetActive(true);
            _actionSelector.gameObject.SetActive(true);

            var itemConfirmedSelection = new HeapContainer<bool>();
            var itemSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                UpdateFoodItemsButtonsContent();

                if (itemSelectedButtonId.Value >= _playerData.FoodItems.Count) {
                    itemSelectedButtonId.Value = _playerData.FoodItems.Count - 1;
                }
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

                switch (actionSelectedButtonId.Value) {
                    case 0:
                        yield return Routine.WaitForSubroutine(FeedCharacterRoutine(_playerData.FoodItems[itemSelectedButtonId.Value], cancellationToken));
                        break;
                    case 1:
                        yield return Routine.WaitForSubroutine(DisplayInfoRoutine(_playerData.FoodItems[itemSelectedButtonId.Value].Item, cancellationToken));
                        break;
                    case 2:
                        DropItem(_playerData.FoodItems[itemSelectedButtonId.Value]);
                        break;
                    default:
                        throw new NotImplementedException($"Unhandled button id: {actionSelectedButtonId.Value}");
                }
            }

            _itemButtonSelector.gameObject.SetActive(false);
            _actionSelector.gameObject.SetActive(false);
        }

        private void DropItem(PlayerData.ItemAmountPair<FoodItem> itemAmountPair) {
            itemAmountPair.Amount--;

            if (itemAmountPair.Amount < 1) {
                _playerData.RemoveFoodItem(itemAmountPair.Item);
            }
        }

        private IEnumerator<Routine> FeedCharacterRoutine(PlayerData.ItemAmountPair<FoodItem> itemAmountPair, CancellationToken cancellationToken) {
            _actionSelector.gameObject.SetActive(false);    
            _itemButtonSelector.gameObject.SetActive(false);
            _feedCharacterSelector.gameObject.SetActive(true);

            var characterConfirmedSelection = new HeapContainer<bool>();
            var characterSelectedButtonId = new HeapContainer<int>();

            var characterBlockSelectionCondition = new Func<int, bool>((id) => itemAmountPair.Amount < 1); 

            while (!cancellationToken.IsCancellationRequested) {
                UpdateFeedCharactersButtonsContent();

                yield return Routine.WaitForSubroutine(_feedCharacterSelector.SelectButtonRoutine(characterConfirmedSelection, characterSelectedButtonId, cancellationToken, blockSelectionCondition: characterBlockSelectionCondition));

                if (!characterConfirmedSelection) {
                    break;
                }

                _playerData.PartyMembers[characterSelectedButtonId.Value].Health += itemAmountPair.Item.RestoreHealth;
                _playerData.PartyMembers[characterSelectedButtonId.Value].Mana += itemAmountPair.Item.RestoreMana;

                itemAmountPair.Amount--;
            }

            if (itemAmountPair.Amount < 1) {
                _playerData.RemoveFoodItem(itemAmountPair.Item);
            }

            _actionSelector.gameObject.SetActive(true);
            _itemButtonSelector.gameObject.SetActive(true);
            _feedCharacterSelector.gameObject.SetActive(false);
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

        private void UpdateFoodItemsButtonsContent() {
            _itemButtonSelector.SetButtonsContent(
                sourceLength: _playerData.FoodItems.Count,
                bindItem: (id, button) => {
                    var name = _playerData.FoodItems[id].Item.ShortName;
                    var amount = _playerData.FoodItems[id].Amount > 1
                        ? $"(x{_playerData.FoodItems[id].Amount})"
                        : string.Empty;

                    ((TextButton)button).Text = $"{name} {amount}";
                }
            );
        }

        private void UpdateFeedCharactersButtonsContent() {
            _feedCharacterSelector.SetButtonsContent(
                sourceLength: _playerData.PartyMembers.Count,
                bindItem: (id, button) => ((CharacterFeedButton)button).Initialize(_playerData.PartyMembers[id])
            );
        }
    }
}
