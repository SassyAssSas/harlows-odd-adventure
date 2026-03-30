using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class EquipMenu : Menu {
        [SerializeField]
        private Image _characterIcon;

        [SerializeField]
        private ListButtonSelector _equippedItemsButtonSelector;

        [SerializeField]
        private ExtendListButtonSelector _equipmentShortButtonSelector;

        [SerializeField]
        private ExtendListButtonSelector _equipmentFullButtonSelector;

        [SerializeField]
        private CharacterListButtonSelector _characterSelector;

        [SerializeField]
        private LabeledSeparator _itemsLabeledSeparator;

        [SerializeField]
        private EquipmentStatDeltaView _attackDisplay;

        [SerializeField]
        private EquipmentStatDeltaView _defenseDisplay;

        private SessionModel _sessionModel;

        private ExtendListButtonSelector _itemSelector;

        private int _currentPartyMemberId;
        private int _currentEquipmentSlotId;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        public override void EnablePreview() {
            UpdateContent();
            CanvasGroup.alpha = 0.25f;
        }

        public override void DisablePreview() {
            Hide();
        }

        public override void UpdateContent() {
            ExtendListButtonSelector itemSelector;

            if (_sessionModel.PartyMembers.Count == 1) {
                _characterSelector.gameObject.SetActive(false);
                _equipmentShortButtonSelector.Hide();
                _equipmentFullButtonSelector.Hide();

                itemSelector = _equipmentFullButtonSelector;
            }
            else {
                _characterSelector.gameObject.SetActive(true);
                _equipmentShortButtonSelector.Hide();
                _equipmentFullButtonSelector.Hide();

                itemSelector = _equipmentShortButtonSelector;
            }

            _itemSelector = itemSelector;

            _characterSelector.SetButtonsContent(_sessionModel.PartyMembers.Count, (id, button) => {
                var character = _sessionModel.PartyMembers[id];
                ((ImageButton)button).Initialize(character.Icon, character.AssociatedColor);
            });

            UpdateStats(0);
            _characterIcon.sprite = _sessionModel.PartyMembers[0].MenuAvatar;
            SetEquippedItemsButtonsContent(0);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            Show();
            
            UpdateContent();

            if (_sessionModel.PartyMembers.Count == 1) {
                _currentPartyMemberId = 0;

                yield return Routine.WaitForSubroutine(SelectEquipmentSlotRoutine(_sessionModel.PartyMembers[0], cancellationToken));
            }
            else {
                yield return Routine.WaitForSubroutine(SelectCharacterRoutine(cancellationToken));
            }

            Hide();
        }

        private IEnumerator<Routine> SelectCharacterRoutine(CancellationToken cancellationToken) {
            var confirmedSelection = new HeapContainer<bool>();
            var selectedId = new HeapContainer<int>();

            var onButtonSwitch = new Action<int, int>((previous, current) => {
                if (_characterSelector.TryGetSelectionMarkerImage(out RawImage image)) {
                    image.color = _sessionModel.PartyMembers[current].AssociatedColor;
                }

                UpdateStats(current);
                SetEquippedItemsButtonsContent(current);
                _characterIcon.sprite = _sessionModel.PartyMembers[current].MenuAvatar;
            });

            onButtonSwitch.Invoke(0, 0);
            
            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_characterSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedSelection,
                    selectedContentId: selectedId,
                    cancellationToken: cancellationToken,
                    onButtonSwitch: onButtonSwitch,
                    hideMarkerAfterConfirm: false,
                    keepButtonSelectedOnConfirm: true
                ));

                if (!confirmedSelection.Value) {
                    break;
                }

                _currentPartyMemberId = selectedId.Value;

                var characterModel = _sessionModel.PartyMembers[selectedId.Value];

                yield return Routine.WaitForSubroutine(SelectEquipmentSlotRoutine(characterModel, cancellationToken));

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SelectEquipmentSlotRoutine(CharacterModel characterModel, CancellationToken cancellationToken) {
            _itemSelector.ShowPreview();
            _itemsLabeledSeparator.ShowLabel();

            var confirmedEquipmentSlotSelection = new HeapContainer<bool>();
            var selectedEquipmentSlotId = new HeapContainer<int>();

            var filteredItems = new List<ItemAmountPair<Equipment>>();

            var blockSelectionCondition = new Func<int, bool>((id) => filteredItems.Count == 0 && !characterModel.HasEquipmentOfType((EquipmentType)id));

            var onSlotButtonSwitch = new Action<int, int>((previous, current) => {
                _itemsLabeledSeparator.SetState(current);

                filteredItems = FilterEquipment(characterModel, current);

                SetItemButtonsContent(filteredItems);
            });

            var onItemButtonSwitch = new Action<int, int>((previous, current) => {
                var item = filteredItems[current];

                if (characterModel.TryGetEquipmentByType(item.Item.Type, out Equipment equippedItem)) {
                    _attackDisplay.Delta = item.Item.Attack - equippedItem.Attack;
                    _defenseDisplay.Delta = item.Item.Defense - equippedItem.Defense;
                }
                else {
                    _attackDisplay.Delta = item.Item.Attack;
                    _defenseDisplay.Delta = item.Item.Defense;
                }
            });

            onSlotButtonSwitch.Invoke(0, 0);

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_equippedItemsButtonSelector.SelectButtonRoutine(
                    confirmedEquipmentSlotSelection,
                    selectedEquipmentSlotId,
                    cancellationToken,
                    onSlotButtonSwitch,
                    blockSelectionCondition
                ));

                if (!confirmedEquipmentSlotSelection.Value) {
                    break;
                }

                _currentEquipmentSlotId = selectedEquipmentSlotId.Value;
                var currentEquipmentType = (EquipmentType)_currentEquipmentSlotId;

                var confirmedItemSelection = new HeapContainer<bool>();
                var selectedItemId = new HeapContainer<int>();

                if (filteredItems.Count == 0) {
                    if (characterModel.TryGetEquipmentByType(currentEquipmentType, out Equipment e)) {
                        _sessionModel.EquipmentItems.Add(e, 1);
                        characterModel.RemoveEquipmentOfType(currentEquipmentType);

                        filteredItems = FilterEquipment(characterModel, _currentEquipmentSlotId);
                        SetItemButtonsContent(filteredItems);
                        SetEquippedItemsButtonsContent(_currentPartyMemberId);

                        _attackDisplay.Value = characterModel.GetTotalAttack();
                        _defenseDisplay.Value = characterModel.GetTotalDefense();
                    }
                    else {
                        Debug.LogError("Item disappeared???");
                        continue;
                    }
                    
                    SetItemButtonsContent(filteredItems);
                }

                onItemButtonSwitch.Invoke(0, 0);
                
                yield return Routine.WaitForSubroutine(_itemSelector.SelectButtonRoutine(confirmedItemSelection, selectedItemId, cancellationToken, onItemButtonSwitch));

                _itemSelector.ShowPreview();
                _itemSelector.ResetSelector();

                _attackDisplay.Delta = 0;
                _defenseDisplay.Delta = 0;

                if (!confirmedItemSelection.Value) {
                    continue;
                }

                var selectedItem = filteredItems[selectedItemId];
                
                if (characterModel.TryGetEquipmentByType(selectedItem.Item.Type, out Equipment equipedItem)) {
                    _sessionModel.EquipmentItems.Add(equipedItem, 1);
                }

                _sessionModel.EquipmentItems.Remove(selectedItem.Item, 1);
                characterModel.SetEquipmentInFittingSlot(selectedItem.Item);

                SetEquippedItemsButtonsContent(_currentPartyMemberId);

                filteredItems = FilterEquipment(characterModel, _currentEquipmentSlotId);
                SetItemButtonsContent(filteredItems);

                _attackDisplay.Value = characterModel.GetTotalAttack();
                _defenseDisplay.Value = characterModel.GetTotalDefense();

                yield return Routine.NextFrame();
            }

            _itemsLabeledSeparator.HideLabel();
            _itemSelector.Hide();
        }

        private void UpdateStats(int partyMemberIndex) {
            var characterModel = _sessionModel.PartyMembers[partyMemberIndex];
            
            _attackDisplay.Value = characterModel.GetTotalAttack();
            _defenseDisplay.Value = characterModel.GetTotalDefense();
        }

        private void SetEquippedItemsButtonsContent(int partyMemberIndex) {
            var characterModel = _sessionModel.PartyMembers[partyMemberIndex];

            _equippedItemsButtonSelector.SetButtonsContent(characterModel.EquipmentSlots.Length, (id, button) => {
                var textButton = (TextButton)button;

                if (characterModel.EquipmentSlots[id].TryGetEquipment(out Equipment equipment)) {
                    textButton.Text = equipment.GetNameForWithMaxMonoCharactersAmount(13);

                    textButton.Faded = false;
                }
                else {
                    var name = characterModel.EquipmentSlots[id].Type switch {
                        EquipmentType.Weapon => "WEAPON",
                        EquipmentType.Armor => "ARMOR",
                        EquipmentType.Shield => "SHIELD",
                        EquipmentType.Boost => "BOOST",
                        _ => throw new NotImplementedException($"Unhandled case {characterModel.EquipmentSlots[id].Type}"),
                    };

                    textButton.Text = $"[NO {name}]";
                    textButton.Faded = true;
                }
            });
        }

        private List<ItemAmountPair<Equipment>> FilterEquipment(CharacterModel characterModel, int slotId) {
            return _sessionModel.EquipmentItems.Where(l => l.Item.Type == (EquipmentType)slotId && (!l.Item.UseWhitelist || l.Item.EquipWhilelist.Contains(characterModel.Config)))
                                                                                                                                                 .ToList();
        }

        private void SetItemButtonsContent(List<ItemAmountPair<Equipment>> items) {
            _itemSelector.SetButtonsContent(items.Count, (id, button) => {
                var textButton = (LabelValueButton)button;
                var pair = items[id];

                var amountText = pair.Amount > 1
                    ? $"(x{pair.Amount})"
                    : string.Empty;

                textButton.SetTextAndValue(pair.Item.GetNameForWithMaxMonoCharactersAmount(13), amountText);
            });
        }
    }
}