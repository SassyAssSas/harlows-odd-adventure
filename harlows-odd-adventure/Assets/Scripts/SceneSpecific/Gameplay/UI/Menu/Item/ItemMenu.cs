using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class ItemMenu : Menu {
        [Inject]
        private SessionModel _playerData;

        [SerializeField]
        private Menu[] submenus;

        [SerializeField]
        private ListButtonSelector _navigationButtonSelector;

        private InputService input;

        private void Awake() {
            input = new();
            input.Enable();
        }

        public void Start() {
            gameObject.SetActive(false);
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            gameObject.SetActive(true);

            var blockSelectionCondition = new Func<int, bool>((id) => {
                return (id == 0 && _playerData.FoodItems.Count == 0) || // Can't open item menu if there are no items
                       (id == 2 && _playerData.KeyItems.Count == 0); // Can't open key menu if there are no key items
            });

            var onButtonSwitch = new Action<int, int>((previousId, currentId) => {
                submenus[previousId].DisablePreview();
                submenus[currentId].EnablePreview();
            });

            submenus[0].EnablePreview();

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForFixedUpdate();

                yield return Routine.WaitForSubroutine(_navigationButtonSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedButtonId, cancellationToken, onButtonSwitch, blockSelectionCondition, keepButtonSelectedOnConfirm: true));

                if (!navigationConfirmedSelection) {
                    break;
                }

                yield return Routine.WaitForSubroutine(submenus[navigationSelectedButtonId.Value].BrowseRoutine(cancellationToken, this));

                submenus[navigationSelectedButtonId.Value].EnablePreview();
            }

            for (int i = 0; i < submenus.Length; i++) {
                submenus[i].DisablePreview();
            }

            gameObject.SetActive(false);
        }
    }
}
