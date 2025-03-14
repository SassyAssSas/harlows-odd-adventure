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
        private ListButtonSelector _itemSelector;

        [SerializeField]
        private ItemInfoView _itemInfoView;

        private ShopConfig _shopConfig;

        private SessionModel _sessionModel;

        [SerializeField]
        private TextTyper _cattyItemDescriptionText;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> BrowseRoutine(ShopConfig shopConfig, CancellationToken cancellationToken = default) {
            _itemSelector.gameObject.SetActive(true);

            _shopConfig = shopConfig;

            _itemSelector.SetButtonsContent(_shopConfig.FoodItems.Length, (id, button) => {
                ((LabelTwoValuesButton)button).SetTextAndValues(_shopConfig.FoodItems[id].Name, string.Empty, $"{_shopConfig.FoodItems[id].BuyPrice} G");
            });

            var blockSelectionCondition = new Func<int, bool>((id) => {
                return _sessionModel.Gold.Value < _shopConfig.FoodItems[id].BuyPrice;
            });

            var onButtonSwitch = new Action<int, int>((previous, current) => {
                _itemInfoView.Initialize(_shopConfig.FoodItems[current]);
                Routine.Run(_cattyItemDescriptionText.TypeTextRoutine(_shopConfig.FoodItems[current].CattyDescription, false));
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

                _sessionModel.Gold.Value -= _shopConfig.FoodItems[selectedId].BuyPrice;
                _sessionModel.FoodItems.Add(_shopConfig.FoodItems[selectedId], 1);

                yield return Routine.NextFrame();
            }

            Routine.Run(_itemInfoView.MoveOutRoutine(cancellationToken));

            _cattyItemDescriptionText.Clear();

            _itemSelector.gameObject.SetActive(false);
        }
    }
}
