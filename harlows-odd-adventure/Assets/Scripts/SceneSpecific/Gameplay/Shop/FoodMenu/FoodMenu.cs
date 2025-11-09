using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Shop {
    public class FoodMenu : MonoBehaviour {
        [SerializeField]
        private ExtendListButtonSelector _itemSelector;

        [SerializeField]
        private ItemInfoView _itemInfoView;

        [SerializeField]
        private ItemAmountView _itemAmountDisplay;

        private ShopConfig _shopConfig;

        private SessionModel _sessionModel;

        [SerializeField]
        private TextTyper _cattyItemDescriptionText;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> BrowseRoutine(ShopConfig shopConfig, CancellationToken cancellationToken = default) {
            _itemSelector.ResetSelector();

            _itemSelector.gameObject.SetActive(true);
            _itemAmountDisplay.gameObject.SetActive(true);
            _shopConfig = shopConfig;

            _itemSelector.SetButtonsContent(_shopConfig.FoodItems.Length, (id, button) => {
                ((LabelTwoValuesButton)button).SetTextAndValues(_shopConfig.FoodItems[id].Name, string.Empty, $"{_shopConfig.FoodItems[id].BuyPrice} G");
            });

            var blockSelectionCondition = new Func<int, bool>((id) => {
                var item = _shopConfig.FoodItems[id];

                return _sessionModel.Gold.Value < item.BuyPrice ||
                       _sessionModel.FoodItems.GetAmountOf(item) >= 99;
            });

            var onButtonSwitch = new Action<int, int>((previous, current) => {
                var item = _shopConfig.FoodItems[current];

                _itemInfoView.Initialize(item);
                _itemAmountDisplay.Amount = _sessionModel.FoodItems.GetAmountOf(item);

                Routine.Run(_cattyItemDescriptionText.TypeTextRoutine(item.CattyDescription, false));
            });

            onButtonSwitch.Invoke(0, 0);

            Routine.Run(_itemInfoView.MoveInRoutine(cancellationToken));

            var confirmedSelection = new HeapContainer<bool>();
            var selectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_itemSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedSelection,
                    selectedContentId: selectedId,
                    cancellationToken: cancellationToken,
                    onButtonSwitch: onButtonSwitch,
                    blockSelectionCondition: blockSelectionCondition,
                    hideMarkerAfterConfirm: false,
                    keepButtonSelectedOnConfirm: true
                ));

                if (!confirmedSelection) {
                    break;   
                }

                var selectedItem = _shopConfig.FoodItems[selectedId];

                _sessionModel.Gold.Value -= selectedItem.BuyPrice;
                _sessionModel.FoodItems.Add(selectedItem, 1);
                _itemAmountDisplay.Amount++;

                yield return Routine.NextFrame();
            }

            Routine.Run(_itemInfoView.MoveOutRoutine(cancellationToken));

            _cattyItemDescriptionText.Clear();
            _itemAmountDisplay.gameObject.SetActive(false);
            _itemSelector.gameObject.SetActive(false);
        }
    }
}
