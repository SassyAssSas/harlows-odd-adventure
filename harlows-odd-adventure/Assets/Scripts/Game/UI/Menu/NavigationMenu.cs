using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(ButtonSelector))]
    public class NavigationMenu : MonoBehaviour {
        [Header("Services")]
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [Header("Menus")]
        [SerializeField]
        private Submenu[] submenus;

        private ButtonSelector _buttonSelector;

        private InputService input;

        private CancellationTokenSource cts;

        private void Awake() {
            input = new();
            input.Enable();

            _buttonSelector = GetComponent<ButtonSelector>();

            cts = new();
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }

        public IEnumerator<Routine> AttemptOpenRoutine(CancellationToken cancellationToken = default) {
            if (!input.Player.C.WasPressedThisFrame()) {
                yield break;
            }

            gameObject.SetActive(true);

            _audioPlayer.PlayOneShot("sfx-menu-move");

            var navigationButtonConfirmedSelection = new HeapContainer<bool>();
            var navigationButtonSelectionId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(navigationButtonConfirmedSelection, navigationButtonSelectionId, cancellationToken));

                if (!navigationButtonConfirmedSelection) {
                    break;
                }

                var selectedMenu = submenus[navigationButtonSelectionId];

                yield return Routine.WaitForSubroutine(selectedMenu.ShowRoutine(cancellationToken));

                yield return Routine.NextFrame();
            }

            gameObject.SetActive(false);
        }
    }
}
