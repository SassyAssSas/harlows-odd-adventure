using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(ListButtonSelector))]
    public class NavigationMenu : Menu {
        [Header("Menus")]
        [SerializeField]
        private MiniatureStatsDisplay _miniStatsDisplay;

        [SerializeField]
        private Menu[] submenus;

        private ListButtonSelector _buttonSelector;

        private AudioPlayer _audioPlayer;

        private InputService input;
        private CancellationTokenSource cts;

        public bool CanBeOpened { get; set; } = true;

        [Inject]
        public void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();
            input.Enable();
        
            _buttonSelector = GetComponent<ListButtonSelector>();

            cts = new();
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();

            input.Disable();
            input.Dispose();
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            if (!input.Player.C.WasPressedThisFrame() || !CanBeOpened) {
                yield break;
            }

            _miniStatsDisplay.UpdateStats();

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

                yield return Routine.WaitForSubroutine(selectedMenu.BrowseRoutine(cancellationToken, this));
            }

            gameObject.SetActive(false);
        }
    }
}
