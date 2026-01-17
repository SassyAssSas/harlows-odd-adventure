using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Shop {
    public class SellItemMenu : MonoBehaviour {
        [SerializeField]
        private ExtendListButtonSelector _itemSelector;

        [SerializeField]
        private TextTyper _cattyItemDescriptionText;

        [SerializeField]
        private TextLine _cattyComment;

        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> SellFoodRoutine(CancellationToken cancellationToken = default) {
            var sellCallback = new Action<int>((id) => {
                _sessionModel.Gold.Value = Mathf.Clamp(_sessionModel.Gold.Value + _sessionModel.FoodItems[id].Item.SellPrice, 0, Constants.MaxGold);
                _sessionModel.FoodItems.RemoveAt(id, 1);
            });

            var setButtonsContent = new Action(() => {
                _itemSelector.SetButtonsContent(_sessionModel.FoodItems.Count, (id, button) => {
                    var name = _sessionModel.FoodItems[id].Item.ShortestName;
                    var amount = _sessionModel.FoodItems[id].Amount <= 999
                        ? $"(x{_sessionModel.FoodItems[id].Amount})"
                        : $"(x999+)";
                    var price = $"{_sessionModel.FoodItems[id].Item.SellPrice} G";

                    ((LabelTwoValuesButton)button).SetTextAndValues(name, amount, price);
                });
            });

            yield return Routine.WaitForSubroutine(SellRoutine(sellCallback, setButtonsContent, cancellationToken));
        }

        public IEnumerator<Routine> SellEquipmentRoutine(CancellationToken cancellationToken = default) {
            var sellCallback = new Action<int>((id) => {
                _sessionModel.Gold.Value = Mathf.Clamp(_sessionModel.Gold.Value + _sessionModel.EquipmentItems[id].Item.SellPrice, 0, Constants.MaxGold);
                _sessionModel.EquipmentItems.RemoveAt(id, 1);
            });

            var setButtonsContent = new Action(() => {
                _itemSelector.SetButtonsContent(_sessionModel.EquipmentItems.Count, (id, button) => {
                    var name = _sessionModel.EquipmentItems[id].Item.ShortestName;
                    var amount = _sessionModel.EquipmentItems[id].Amount <= 999
                        ? $"(x{_sessionModel.EquipmentItems[id].Amount})"
                        : $"(x999+)";
                    var price = $"{_sessionModel.EquipmentItems[id].Item.SellPrice} G";

                    ((LabelTwoValuesButton)button).SetTextAndValues(name, amount, price);
                });
            });

            yield return Routine.WaitForSubroutine(SellRoutine(sellCallback, setButtonsContent, cancellationToken));
        }

        public IEnumerator<Routine> SellRoutine(Action<int> sellCallback, Action setButtonsContent, CancellationToken cancellationToken = default) {
            _itemSelector.gameObject.SetActive(true);

            Routine.Run(_cattyItemDescriptionText.TypeTextRoutine(_cattyComment, false, cancellationToken));

            var confirmedSelection = new HeapContainer<bool>();
            var selectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                setButtonsContent.Invoke();

                yield return Routine.WaitForSubroutine(_itemSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedSelection,
                    selectedContentId: selectedId,
                    cancellationToken: cancellationToken,
                    hideMarkerAfterConfirm: false
                ));

                if (!confirmedSelection) {
                    break;
                }

                sellCallback.Invoke(selectedId.Value);

                yield return Routine.NextFrame();
            }

            _cattyItemDescriptionText.Clear();

            _itemSelector.gameObject.SetActive(false);
        }
    }
}