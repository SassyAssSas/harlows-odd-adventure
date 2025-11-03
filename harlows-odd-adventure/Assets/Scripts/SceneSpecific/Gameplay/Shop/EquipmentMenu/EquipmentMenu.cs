using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;
using static Codice.CM.Common.CmCallContext;

namespace Violoncello.Harlow.Gameplay.Shop {
    public class EquipmentMenu : MonoBehaviour {
        [SerializeField]
        private ListButtonSelector _characterSelector;

        [SerializeField]
        private RawImage _characterSelectorMarker;

        [SerializeField]
        private ListButtonSelector _itemSelector;

        [SerializeField]
        private ItemInfoView _itemInfoView;

        [SerializeField]
        private TextMeshProUGUI _description;

        [SerializeField]
        private ItemAmountView _itemAmountDisplay;

        [SerializeField]
        private TextTyper _cattyItemDescriptionText;

        private SessionModel _sessionModel;

        private ShopConfig _shopConfig;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> BrowseRoutine(ShopConfig shopConfig, CancellationToken cancellationToken = default) {
            _shopConfig = shopConfig;

            yield return _sessionModel.PartyMembers.Count == 1
                ? Routine.WaitForSubroutine(SelectItemRoutine(cancellationToken))
                : Routine.WaitForSubroutine(SelectCharacterAndItemRoutine(cancellationToken));
        }

        private IEnumerator<Routine> SelectItemRoutine(CancellationToken cancellationToken) {
            gameObject.SetActive(true);
            _itemSelector.gameObject.SetActive(true);

            _itemSelector.Show();

            var filteredItems = _shopConfig.EquipmentItems.Where(e => !e.UseWhitelist || e.EquipWhilelist.Contains(_sessionModel.PartyMembers[0].Config))
                                                          .OrderBy(e => e.Slot)
                                                          .ToArray();

            _itemSelector.SetButtonsContent(filteredItems.Length, (id, button) => {
                var item = filteredItems[id];

                ((LabelValueButton)button).SetTextAndValue(item.Name, $"{item.BuyPrice} G");
            });

            yield return Routine.WaitForSubroutine(SelectItemRoutine(filteredItems, cancellationToken));

            gameObject.SetActive(false);
            _itemSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectCharacterAndItemRoutine(CancellationToken cancellationToken) {
            gameObject.SetActive(true);
            _itemSelector.gameObject.SetActive(true);
            _characterSelector.gameObject.SetActive(true);

            _itemSelector.ShowPreview();

            var filteredItemsCache = new Dictionary<int, Equipment[]>();

            var onButtonSwitch = new Action<int, int>((previous, current) => {
                _characterSelectorMarker.color = _sessionModel.PartyMembers[current].AssociatedColor;

                if (!filteredItemsCache.ContainsKey(current)) {
                    filteredItemsCache[current] = _shopConfig.EquipmentItems.Where(e => !e.UseWhitelist || e.EquipWhilelist.Contains(_sessionModel.PartyMembers[current].Config))
                                                             .OrderBy(e => e.Slot)
                                                             .ToArray();
                }

                _itemSelector.SetButtonsContent(filteredItemsCache[current].Length, (id, button) => {
                    var item = filteredItemsCache[current][id];

                    ((LabelValueButton)button).SetTextAndValue(item.Name, $"{item.BuyPrice} G");
                });
            });

            onButtonSwitch.Invoke(0, 0);

            _characterSelector.SetButtonsContent(_sessionModel.PartyMembers.Count, (id, button) => {
                var character = _sessionModel.PartyMembers[id];
                ((ImageButton)button).Initialize(character.Icon, character.AssociatedColor);
            });

            var confirmedCharacterSelection = new HeapContainer<bool>();
            var selectedCharacterId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_characterSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedCharacterSelection,
                    selectedContentId: selectedCharacterId,
                    cancellationToken: cancellationToken,
                    onButtonSwitch: onButtonSwitch,
                    hideMarkerAfterConfirm: false,
                    keepButtonSelectedOnConfirm: true
                ));

                if (!confirmedCharacterSelection) {
                    break;
                }

                _itemSelector.Show();

                yield return Routine.WaitForSubroutine(SelectItemRoutine(filteredItemsCache[selectedCharacterId.Value], cancellationToken));

                _itemSelector.ShowPreview();

                yield return Routine.NextFrame();
            }

            gameObject.SetActive(false);
            _itemSelector.gameObject.SetActive(false);
            _characterSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectItemRoutine(Equipment[] items, CancellationToken cancellationToken) {
            _itemAmountDisplay.gameObject.SetActive(true);
            Routine.Run(_itemInfoView.MoveInRoutine(cancellationToken));

            var onButtonSwitch = new Action<int, int>((previous, current) => {
                var item = items[current];

                _itemInfoView.Initialize(item);
                _itemAmountDisplay.Amount = _sessionModel.EquipmentItems.GetAmountOf(item);

                Routine.Run(_cattyItemDescriptionText.TypeTextRoutine(item.CattyDescription, false));
            });

            onButtonSwitch.Invoke(0, 0);

            var blockSelectionCondition = new Func<int, bool>((id) => {
                return _sessionModel.Gold.Value < items[id].BuyPrice ||
                       _sessionModel.EquipmentItems.GetAmountOf(items[id]) >= 99;
            });

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_itemSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedSelection, 
                    selectedContentId: selectedContentId, 
                    cancellationToken: cancellationToken,
                    onButtonSwitch: onButtonSwitch,
                    blockSelectionCondition: blockSelectionCondition,
                    hideMarkerAfterConfirm: false
                ));

                if (!confirmedSelection) {
                    break;
                }

                _sessionModel.Gold.Value -= items[selectedContentId].BuyPrice;
                _sessionModel.EquipmentItems.Add(items[selectedContentId], 1);
                _itemAmountDisplay.Amount++;

                yield return Routine.NextFrame();
            }

            Routine.Run(_itemInfoView.MoveOutRoutine(cancellationToken));
            _cattyItemDescriptionText.Clear();
            _itemAmountDisplay.gameObject.SetActive(false);
        }
    }
}
