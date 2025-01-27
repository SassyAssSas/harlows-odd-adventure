using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class ItemMenu : Submenu {
        [SerializeField]
        private GameData _gameData;

        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private ButtonSelector _navigationButtonSelector;

        [SerializeField]
        private ButtonSelector _itemButtonSelector;

        [SerializeField]
        private ButtonSelector _actionSelector;

        private InputService input;

        private void Awake() {
            input = new();
            input.Enable();

            gameObject.SetActive(false);
        }

        public override IEnumerator<Routine> ShowRoutine(CancellationToken cancellationToken) {
            gameObject.SetActive(true);

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                _itemButtonSelector.SetButtonsContent(
                    sourceLength: _gameData.FoodItems.Count,
                    bindItem: (id, button) => ((TextboxTextButton)button).Text = $"{_gameData.FoodItems[id].Item.ShortName} (x{_gameData.FoodItems[id].Amount})"
                );

                var onButtonSwitch = new Action<int>((id) => {
                    switch (id) {
                        case 0:
                            _itemButtonSelector.SetButtonsContent(
                                sourceLength: _gameData.FoodItems.Count,
                                bindItem: (id, button) => ((TextboxTextButton)button).Text = $"{_gameData.FoodItems[id].Item.ShortName} (x{_gameData.FoodItems[id].Amount})"
                            );
                            break;
                        case 1:
                            
                            break;
                        case 2:
                            _itemButtonSelector.SetButtonsContent(
                                 sourceLength: _gameData.FoodItems.Count,
                                 bindItem: (id, button) => ((TextboxTextButton)button).Text = $"{_gameData.FoodItems[id].Item.ShortName} (x{_gameData.FoodItems[id].Amount})"
                             );
                            break;
                    }
                });

                yield return Routine.WaitForSubroutine(_navigationButtonSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedButtonId, cancellationToken, onButtonSwitch));

                if (!navigationConfirmedSelection) {
                    break;
                }

                yield return navigationSelectedButtonId.Value switch {
                    0 => Routine.WaitForSubroutine(SelectItemRoutine(cancellationToken)),
                    1 => Routine.WaitForSubroutine(SelectEquipRoutine(cancellationToken)),
                    2 => Routine.WaitForSubroutine(SelectKeyRoutine(cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled button id: {navigationSelectedButtonId.Value}")
                };
            }

            gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectItemRoutine(CancellationToken cancellationToken) {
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
                    1 => Routine.WaitForSubroutine(DisplayInfoRoutine(_gameData.FoodItems[itemSelectedButtonId.Value].Item, cancellationToken)),
                    2 => Routine.NextFrame(), // TEMP
                    _ => throw new NotImplementedException($"Unhandled button id: {actionSelectedButtonId.Value}")
                };
            }
        }

        private IEnumerator<Routine> SelectEquipRoutine(CancellationToken cancellationToken) {
            var equipConfirmedSelection = new HeapContainer<bool>();
            var equipSelectedButtonId = new HeapContainer<int>();
            
            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(_itemButtonSelector.SelectButtonRoutine(equipConfirmedSelection, equipSelectedButtonId, cancellationToken));

                if (!equipConfirmedSelection) {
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
                    1 => Routine.WaitForSubroutine(DisplayInfoRoutine(_gameData.Equipment[actionSelectedButtonId.Value].Item, cancellationToken)),
                    2 => Routine.NextFrame(), // TEMP
                    _ => throw new NotImplementedException($"Unhandled button id: {actionSelectedButtonId.Value}")
                };

            }
        }

        private IEnumerator<Routine> SelectKeyRoutine(CancellationToken cancellationToken) {
            var keyConfirmedSelection = new HeapContainer<bool>();
            var keySelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

            }
        }

        private IEnumerator<Routine> DisplayInfoRoutine(Item item, CancellationToken cancellationToken) {
            gameObject.SetActive(false);

            var text = string.Empty;

            switch (item) {
                case FoodItem foodItem: {
                    var restores = new List<string>(2);

                    if (foodItem.RestoreHealth > 0) {
                        restores.Add($"{foodItem.RestoreHealth} HP");
                    }

                    if (foodItem.RestoreMana > 0) {
                        restores.Add($"{foodItem.RestoreMana} MANA");
                    }

                    text = $"* \"{foodItem.ShortName}\" - {string.Join(" and ", restores)}.\n" +
                           $"{foodItem.Description}";

                    break;
                }
                case Equipment equipment: {
                    text = $"* \"{equipment.ShortName}\" - ATK: {equipment.Attack} DEF: {equipment.Defense}.\n" +
                           $"{equipment.Description}";

                    break;
                }
                case KeyItem keyItem: {
                    text = $"* \"{keyItem.ShortName}\".\n" +
                           $"{keyItem.Description}";

                    break;
                }
                default:
                    throw new NotImplementedException($"Unhandled item type: {item.GetType()}");
            }
            
            var line = new DialogueLine(
                text: text,
                playbackSpeed: 25
            );

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, true, cancellationToken));

            _textbox.Hide();

            gameObject.SetActive(true);
        }
    }
}
