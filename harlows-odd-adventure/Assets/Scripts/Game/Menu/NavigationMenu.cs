using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEditor;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class NavigationMenu : MonoBehaviour {
        [Header("Services")]
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [Header("Buttons")]
        [SerializeField]
        private TextMeshProUGUI _itemButton;

        [SerializeField]
        private TextMeshProUGUI _statButton;

        [SerializeField]
        private TextMeshProUGUI _cellButton;

        [Header("Markers")]
        [SerializeField]
        private RectTransform _soul;

        [Header("Menus")]
        [SerializeField]
        private StatMenu _statMenu;

        private InputService input;

        private TextMeshProUGUI[] buttons;
        private Submenu[] submenus;

        private static readonly Vector2 SoulOffset = new Vector2(-20f, 0f);

        private CancellationTokenSource cts;

        private void Awake() {
            input = new();
            input.Enable();

            buttons = new TextMeshProUGUI[] {
                _itemButton,
                _statButton,
                _cellButton
            };

            submenus = new Submenu[] {
                _statMenu, // TEMP
                _statMenu,
                _statMenu // TEMP
            };

            cts = new();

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
                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(SelectButtonRoutine(navigationButtonConfirmedSelection, navigationButtonSelectionId, cancellationToken));

                if (!navigationButtonConfirmedSelection) {
                    break;
                }

                var selectedMenu = submenus[navigationButtonSelectionId];

                yield return Routine.WaitForSubroutine(selectedMenu.ShowRoutine(cancellationToken));
            }

            gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectButtonRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedButtonId, CancellationToken cancellationToken) {
            var currentButtonId = selectedButtonId.Value;
            var previousButtonId = currentButtonId;

            _soul.anchoredPosition = buttons[currentButtonId].rectTransform.anchoredPosition + SoulOffset;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                // Cancel
                if (input.Player.C.WasPressedThisFrame() || input.Player.X.WasPressedThisFrame()) {
                    confirmedSelection.Value = false;
                    yield break;
                }

                // Select
                if (input.Player.Z.WasPressedThisFrame()) {
                    confirmedSelection.Value = true;
                    selectedButtonId.Value = currentButtonId;

                    _audioPlayer.PlayOneShot("sfx-menu-select");
                    yield break;
                }

                // Move
                if (input.Player.MoveDown.WasPressedThisFrame()) {
                    currentButtonId = Mathf.Clamp(currentButtonId + 1, 0, buttons.Length - 1);
                }

                if (input.Player.MoveUp.WasPressedThisFrame()) {
                    currentButtonId = Mathf.Clamp(currentButtonId - 1, 0, buttons.Length - 1);
                }

                if (currentButtonId != previousButtonId) {
                    _audioPlayer.PlayOneShot("sfx-menu-move");

                    _soul.anchoredPosition = buttons[currentButtonId].rectTransform.anchoredPosition + SoulOffset;
                }

                previousButtonId = currentButtonId;
            }
        }
    }
}
