using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(ListButtonSelector))]
    public class NavigationMenu : Menu {
        [SerializeField, GetComponent]
        private ListButtonSelector _buttonSelector;

        [SerializeField, GetComponentInChildren]
        private MiniatureStatsDisplay _miniStatsDisplay;

        [SerializeField]
        private Menu[] submenus;

        private InputService input;
        private CancellationTokenSource cts;

        private AudioPlayer _audioPlayer;

        public bool CanBeOpened { get; set; } = true;

        [Inject]
        public void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();
            input.Enable();

            cts = new();
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;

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

        public void UpdateMinuatureStatsDisplay() {
            _miniStatsDisplay.UpdateStats();
        }
    }
}
