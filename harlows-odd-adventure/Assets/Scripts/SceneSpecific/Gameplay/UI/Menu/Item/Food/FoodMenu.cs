using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class FoodMenu : Menu {
        [Inject]
        private Textbox _textbox;

        [Inject]
        private SessionModel _sessionModel;

        [SerializeField]
        private MiniatureStatsDisplay _miniatureStatsDisplay;

        [SerializeField]
        private ListButtonSelector _itemButtonSelector;

        [SerializeField]
        private ListButtonSelector _actionSelector;

        [SerializeField]
        private ListButtonSelector _feedCharacterSelector;

        [SerializeField]
        private int _maxNameWidth = 186;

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

            _itemButtonSelector.DeselectAllButtons();
            _itemButtonSelector.ShowPreview();
            _itemButtonSelector.gameObject.SetActive(true);
        }

        public override void DisablePreview() {
            if (!inPreviewMode) {
                return;
            }

            inPreviewMode = false;

            _itemButtonSelector.DeselectAllButtons();
            _itemButtonSelector.Show();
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

                if (itemSelectedButtonId.Value >= _sessionModel.FoodItems.Count) {
                    itemSelectedButtonId.Value = _sessionModel.FoodItems.Count - 1;
                }
                yield return Routine.WaitForSubroutine(_itemButtonSelector.SelectButtonRoutine(itemConfirmedSelection, itemSelectedButtonId, cancellationToken, keepButtonSelectedOnConfirm: true));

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
                        yield return Routine.WaitForSubroutine(FeedCharacterRoutine(itemSelectedButtonId.Value, cancellationToken));
                        break;
                    case 1:
                        yield return Routine.WaitForSubroutine(DisplayInfoRoutine(_sessionModel.FoodItems[itemSelectedButtonId.Value].Item, cancellationToken));
                        break;
                    case 2:
                        _sessionModel.FoodItems.RemoveAt(itemSelectedButtonId.Value, 1);
                        break;
                    default:
                        throw new NotImplementedException($"Unhandled button id: {actionSelectedButtonId.Value}");
                }

                if (_sessionModel.FoodItems.Count == 0) {
                    break;
                }
            }

            _itemButtonSelector.gameObject.SetActive(false);
            _actionSelector.gameObject.SetActive(false);
        }


        private IEnumerator<Routine> FeedCharacterRoutine(int itemId, CancellationToken cancellationToken) {
            _actionSelector.gameObject.SetActive(false);    
            _itemButtonSelector.gameObject.SetActive(false);
            _feedCharacterSelector.gameObject.SetActive(true);

            var characterConfirmedSelection = new HeapContainer<bool>();
            var characterSelectedButtonId = new HeapContainer<int>();

            var pair = _sessionModel.FoodItems[itemId];
            var characterBlockSelectionCondition = new Func<int, bool>((id) => {
                return pair.Amount < 1 || (!pair.Item.CanBeUsedOnFallen && _sessionModel.PartyMembers[id].Health == 0);
            }); 

            while (!cancellationToken.IsCancellationRequested) {
                UpdateFeedCharactersButtonsContent();

                yield return Routine.WaitForSubroutine(_feedCharacterSelector.SelectButtonRoutine(
                    confirmedSelection: characterConfirmedSelection,
                    selectedContentId: characterSelectedButtonId,
                    cancellationToken: cancellationToken,
                    blockSelectionCondition: characterBlockSelectionCondition
                ));

                if (!characterConfirmedSelection) {
                    break;
                }

                var characterModel = _sessionModel.PartyMembers[characterSelectedButtonId.Value];

                var isFallen = characterModel.Health == 0;
                var restoreHealth = isFallen
                    ? pair.Item.RestoreHealthForFallenInPercents
                        ? Mathf.RoundToInt(pair.Item.RestoreHealthForFallen / 100f * characterModel.MaxHealth)
                        : pair.Item.RestoreHealthForFallen
                    : pair.Item.RestoreHealthInPercents
                        ? Mathf.RoundToInt(pair.Item.RestoreHealth / 100f * characterModel.MaxHealth)
                        : pair.Item.RestoreHealth;

                characterModel.Health = Mathf.Min(characterModel.Health + restoreHealth, characterModel.MaxHealth);
                characterModel.Mana = Mathf.Min(characterModel.Mana + pair.Item.RestoreMana, 100);

                _sessionModel.FoodItems.RemoveAt(itemId, 1);

                if (characterSelectedButtonId.Value == 0) {
                    _miniatureStatsDisplay.Health = _sessionModel.PartyMembers[0].Health;
                }
            }

            _actionSelector.gameObject.SetActive(true);
            _itemButtonSelector.gameObject.SetActive(true);
            _feedCharacterSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> DisplayInfoRoutine(FoodItem foodItem, CancellationToken cancellationToken) {
            ParentMenu.Hide();
            Hide();

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(foodItem.Description, cancellationToken));

            _textbox.Hide();

            ParentMenu.Show();
            Show();
        }

        private void UpdateFoodItemsButtonsContent() {
            _itemButtonSelector.SetButtonsContent(
                sourceLength: _sessionModel.FoodItems.Count,
                bindItem: (id, button) => {
                    var pair = _sessionModel.FoodItems[id];
                    var labelValueButton = (LabelValueButton)button;

                    string name;
                    
                    if (labelValueButton.GetTextDisplayPreferredSize($"* {pair.Item.Name}").x <= _maxNameWidth) {
                        name = pair.Item.Name;
                    }
                    else if (labelValueButton.GetTextDisplayPreferredSize($"* {pair.Item.ShortName}").x <= _maxNameWidth) {
                        name = pair.Item.ShortName;
                    }
                    else if (labelValueButton.GetTextDisplayPreferredSize($"* {pair.Item.ShortestName}").x <= _maxNameWidth) {
                        name = pair.Item.ShortestName;
                    }
                    else {
                        name = pair.Item.ShortestName;
                        Debug.Log($"\"{pair.Item.Name}\" - all item names are too long to fit in the items list. ");
                    }

                    var amount = pair.Amount > 1
                        ? $"(x{pair.Amount})"
                        : string.Empty;

                    labelValueButton.SetTextAndValue(name, amount);
                }
            );
        }

        private void UpdateFeedCharactersButtonsContent() {
            _feedCharacterSelector.SetButtonsContent(
                sourceLength: _sessionModel.PartyMembers.Count,
                bindItem: (id, button) => ((CharacterFeedButton)button).Initialize(_sessionModel.PartyMembers[id])
            );
        }
    }
}
