using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Gameplay {
    public class ShopActionMenu : Menu {
        [SerializeField]
        private ListButtonSelector _buttonSelector;

        private readonly static string[] ActionButtonsContentDefault = new string[] {
            "Buy", "Sell", "Exit"
        };

        private readonly static string[] ActionButtonsContentWithSpecial = new string[] {
            "Buy", "Sell", "Special", "Exit"
        };

        private readonly static string[] CategoryButtonsContent = new string[] {
            "Food", "Equipment", "Skills", "Back"
        };

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            var buttonsContent = false
                ? ActionButtonsContentWithSpecial
                : ActionButtonsContentDefault;

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                _buttonSelector.SetButtonsContent(buttonsContent.Length, (id, button) => {
                    ((TextButton)button).Text = buttonsContent[id];
                });

                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(confirmedSelection, selectedContentId, cancellationToken, canBeCancelled: false, hideMarkerAfterSelection: false));

                if (selectedContentId == buttonsContent.Length - 1) { // Last id is reserved for the Exit button
                    break;
                }

                yield return selectedContentId.Value switch {
                    0 => Routine.WaitForSubroutine(BuyRoutine(cancellationToken)),
                    1 => Routine.WaitForSubroutine(SellRoutine(cancellationToken)),
                    2 => throw new System.NotImplementedException(),
                    _ => throw new System.NotImplementedException($"Unhandled content id: {selectedContentId.Value}"),
                };

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> BuyRoutine(CancellationToken cancellationToken) {
            _buttonSelector.SetButtonsContent(CategoryButtonsContent.Length, (id, button) => {
                ((TextButton)button).Text = CategoryButtonsContent[id];
            });

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(confirmedSelection, selectedContentId, cancellationToken, hideMarkerAfterSelection: false));

                if (!confirmedSelection || selectedContentId.Value == CategoryButtonsContent.Length - 1) { // Last id is reserved for the Back button
                    break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SellRoutine(CancellationToken cancellationToken) {
            _buttonSelector.SetButtonsContent(CategoryButtonsContent.Length, (id, button) => {
                ((TextButton)button).Text = CategoryButtonsContent[id];
            });

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(confirmedSelection, selectedContentId, cancellationToken, hideMarkerAfterSelection: false));

                if (!confirmedSelection || selectedContentId.Value == CategoryButtonsContent.Length - 1) { // Last id is reserved for the Back button
                    break;
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
