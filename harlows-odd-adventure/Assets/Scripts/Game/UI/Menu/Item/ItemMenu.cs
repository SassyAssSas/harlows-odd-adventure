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

            var onButtonSwitch = new Action<int>((id) => {
                for (int i = 0; i < submenus.Length; i++) {
                    if (i != id) {
                        submenus[i].gameObject.SetActive(false);
                    }
                }

                submenus[id].UpdateContent();
                submenus[id].gameObject.SetActive(true);
            });

            submenus[0].UpdateContent();
            submenus[0].gameObject.SetActive(true);

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(_navigationButtonSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedButtonId, cancellationToken, onButtonSwitch));

                if (!navigationConfirmedSelection) {
                    break;
                }

                yield return Routine.WaitForSubroutine(submenus[navigationSelectedButtonId.Value].BrowseRoutine(cancellationToken, this));
            }

            for (int i = 0; i < submenus.Length; i++) {
                submenus[i].gameObject.SetActive(false);
            }

            gameObject.SetActive(false);
        }
    }
}
