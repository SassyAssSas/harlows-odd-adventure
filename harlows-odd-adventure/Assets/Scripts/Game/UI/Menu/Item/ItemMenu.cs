using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class ItemMenu : Menu {
        [SerializeField]
        private PlayerData _playerData;

        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private Menu[] submenus;

        [SerializeField]
        private ButtonSelector _navigationButtonSelector;

        private InputService input;

        protected override void Awake() {
            base.Awake();

            input = new();
            input.Enable();
        }

        public void Start() {
            gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            gameObject.SetActive(true);

            var onButtonSwitch = new Action<int, int>((previousId, currentId) => {
                submenus[previousId].DisablePreview();
                submenus[currentId].EnablePreview();
            });

            submenus[0].EnablePreview();

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(_navigationButtonSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedButtonId, cancellationToken, onButtonSwitch));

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
