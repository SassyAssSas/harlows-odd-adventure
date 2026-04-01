using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Shop {
    public class ShopActionMenu : MonoBehaviour {
        [SerializeField]
        private ListButtonSelector _buttonSelector;

        [SerializeField]
        private FoodMenu _foodMenu;

        [SerializeField]
        private EquipmentMenu _equipmentMenu;

        [SerializeField]
        private SellItemMenu _sellItemMenu;

        [SerializeField]
        private TextTyper _brattyText;  

        [SerializeField]
        private TextTyper _cattyText;

        private readonly static string[] ActionButtonsContentDefault = new string[] {
            "Buy", "Sell", "Exit"
        };

        private readonly static string[] ActionButtonsContentWithSpecial = new string[] {
            "Buy", "Sell", "Special", "Exit"
        };

        private readonly static string[] CategoryButtonsContent = new string[] {
            "Food", "Equipment", "Back"
        };

        private ShopConfig _shopConfig;

        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> BrowseRoutine(ShopConfig shopConfig, CancellationToken cancellationToken = default) {
            _shopConfig = shopConfig;

            var buttonsContent = false
                ? ActionButtonsContentWithSpecial
                : ActionButtonsContentDefault;

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            Routine.Run(TypeGreetingTextRoutine(cancellationToken));

            while (!cancellationToken.IsCancellationRequested) {
                _buttonSelector.SetButtonsContent(buttonsContent.Length, (id, button) => {
                    ((TextButton)button).Text = buttonsContent[id];
                });

                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedSelection,
                    selectedContentId: selectedContentId,
                    cancellationToken: cancellationToken,
                    canBeCancelled: false,
                    hideMarkerAfterConfirm: false
                ));

                if (selectedContentId == buttonsContent.Length - 1) { // Last id is reserved for the Exit button
                    break;
                }

                yield return selectedContentId.Value switch {
                    0 => Routine.WaitForSubroutine(BuyRoutine(cancellationToken)),
                    1 => Routine.WaitForSubroutine(SellRoutine(cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled content id: {selectedContentId.Value}"),
                };

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> BuyRoutine(CancellationToken cancellationToken) {
            var blockSelectionCondition = new Func<int, bool>((id) => {
                return id switch {
                    0 => _shopConfig.FoodItems.Length == 0,
                    1 => _shopConfig.EquipmentItems.Length == 0,
                    _ => false
                };
            });

            _buttonSelector.SetButtonsContent(CategoryButtonsContent.Length, (id, button) => {
                ((TextButton)button).Text = CategoryButtonsContent[id];
            });

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                _buttonSelector.gameObject.SetActive(true);
                
                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedSelection,
                    selectedContentId: selectedContentId,
                    cancellationToken: cancellationToken,
                    blockSelectionCondition: blockSelectionCondition,
                    hideSelfAfterConfirm: true
                ));

                if (!confirmedSelection || selectedContentId.Value == CategoryButtonsContent.Length - 1) { // Last id is reserved for the Back button
                    break;
                }

                ClearGreetingTextRoutine();

                yield return selectedContentId.Value switch {
                    0 => Routine.WaitForSubroutine(_foodMenu.BrowseRoutine(_shopConfig, cancellationToken)),
                    1 => Routine.WaitForSubroutine(_equipmentMenu.BrowseRoutine(_shopConfig, cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled content id: {selectedContentId.Value}")
                };

                Routine.Run(TypeGreetingTextRoutine(cancellationToken));

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SellRoutine(CancellationToken cancellationToken) {
            var blockSelectionCondition = new Func<int, bool>((id) => {
                return id switch {
                    0 => _sessionModel.FoodItems.Count == 0,
                    1 => _sessionModel.EquipmentItems.Count == 0,
                    _ => false
                };
            });

            _buttonSelector.SetButtonsContent(CategoryButtonsContent.Length, (id, button) => {
                ((TextButton)button).Text = CategoryButtonsContent[id];
            });

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                _buttonSelector.gameObject.SetActive(true);

                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(
                    confirmedSelection: confirmedSelection,
                    selectedContentId: selectedContentId,
                    cancellationToken: cancellationToken,
                    blockSelectionCondition: blockSelectionCondition,
                    hideSelfAfterConfirm: true
                ));

                if (!confirmedSelection || selectedContentId.Value == CategoryButtonsContent.Length - 1) { // Last id is reserved for the Back button
                    break;
                }

                ClearGreetingTextRoutine();

                yield return selectedContentId.Value switch {
                    0 => Routine.WaitForSubroutine(_sellItemMenu.SellFoodRoutine(cancellationToken)),
                    1 => Routine.WaitForSubroutine(_sellItemMenu.SellEquipmentRoutine(cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled content id: {selectedContentId.Value}")
                };

                Routine.Run(TypeGreetingTextRoutine(cancellationToken));

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> TypeGreetingTextRoutine(CancellationToken cancellationToken) {
            var awaiters = new RoutineAwaiter[] {
                Routine.Run(_brattyText.TypeTextRoutine(_shopConfig.BrattyGreetingTextLine, false, cancellationToken)),
                Routine.Run(_cattyText.TypeTextRoutine(_shopConfig.CattyGreetingTextLine, false, cancellationToken))
            };

            yield return Routine.WaitForAll(awaiters);
        }

        private void ClearGreetingTextRoutine() {
            _brattyText.Clear();
            _cattyText.Clear();
        }
    }
}
