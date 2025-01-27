using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class ButtonSelector : MonoBehaviour {
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private MenuButton[] _buttons;

        [SerializeField]
        private Navigation _navigation;

        [SerializeField]
        private Vector2 _selectionMarkerOffset;

        [SerializeField]
        private RectTransform _selectionMarker;

        [SerializeField]
        private PageDisplay _pageDisplay;

        private int _contentSourceLength;
        private Action<int, MenuButton> _bindItem;

        private InputService input;

        private void Awake() {
            input = new();
        }

        public void SetButtonsContent(int sourceLength, Action<int, MenuButton> bindItem) {
            _contentSourceLength = sourceLength;
            _bindItem = bindItem;

            for (int i = 0; i < _buttons.Length; i++) {
                if (i < sourceLength) {
                    _buttons[i].gameObject.SetActive(true);
                    _bindItem.Invoke(i, _buttons[i]);
                }
                else {
                    _buttons[i].gameObject.SetActive(false);
                }
            }

            if (_pageDisplay != null) {
                if (_contentSourceLength > _buttons.Length) {
                    _pageDisplay.gameObject.SetActive(true);

                    _pageDisplay.SetDotsAmount(_contentSourceLength / _buttons.Length);
                }
                else {
                    _pageDisplay.gameObject.SetActive(false);
                }
            }
        }

        public IEnumerator<Routine> SelectButtonRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedButtonId, CancellationToken cancellationToken, Action<int> onButtonSwitch = null) {
            var currentButtonId = selectedButtonId.Value;
            var previousButtonId = currentButtonId;

            var activeButtonsAmount = 0;

            foreach (var button in _buttons) {
                if (button.gameObject.activeInHierarchy) {
                    activeButtonsAmount++;
                }
                else {
                    break;                    
                }
            }

            if (activeButtonsAmount == 0) {
                confirmedSelection.Value = false;
                Debug.LogWarning("Button content was empty.");
                yield break;
            }

            _selectionMarker.gameObject.SetActive(true);

            _selectionMarker.anchoredPosition = _buttons[currentButtonId].RectTransform.anchoredPosition + _selectionMarkerOffset;
            _buttons[currentButtonId].Selected = true;

            input.Enable();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                // Cancel
                if (input.Player.C.WasPressedThisFrame() || input.Player.X.WasPressedThisFrame()) {
                    confirmedSelection.Value = false;
                    break;
                }

                // Select
                if (input.Player.Z.WasPressedThisFrame()) {
                    confirmedSelection.Value = true;
                    selectedButtonId.Value = currentButtonId;

                    _audioPlayer.PlayOneShot("sfx-menu-select");
                    break;
                }

                // Move
                if (WasForwardButtonPressedThisFrame()) {
                    currentButtonId = Mathf.Clamp(currentButtonId + 1, 0, activeButtonsAmount - 1);
                }

                if (WasBackwardButtonPressedThisFrame()) {
                    currentButtonId = Mathf.Clamp(currentButtonId - 1, 0, activeButtonsAmount - 1);
                }

                if (currentButtonId != previousButtonId) {
                    _buttons[currentButtonId].Selected = true;
                    _buttons[previousButtonId].Selected = false;

                    _audioPlayer.PlayOneShot("sfx-menu-move");

                    onButtonSwitch?.Invoke(currentButtonId);

                    _selectionMarker.anchoredPosition = _buttons[currentButtonId].RectTransform.anchoredPosition + _selectionMarkerOffset;
                }

                previousButtonId = currentButtonId;
            }

            _buttons[currentButtonId].Selected = false;

            _selectionMarker.gameObject.SetActive(false);

            input.Disable();
        }

        private bool WasForwardButtonPressedThisFrame() {
            return _navigation switch {
                Navigation.Horizontal => input.Player.MoveRight.WasPressedThisFrame(),
                Navigation.Vertical => input.Player.MoveDown.WasPressedThisFrame(),
                _ => throw new NotImplementedException($"Unhandled case: {_navigation}"),
            };
        }

        private bool WasBackwardButtonPressedThisFrame() {
            return _navigation switch {
                Navigation.Horizontal => input.Player.MoveLeft.WasPressedThisFrame(),
                Navigation.Vertical => input.Player.MoveUp.WasPressedThisFrame(),
                _ => throw new NotImplementedException($"Unhandled case: {_navigation}"),
            };
        }

        private enum Navigation {
            Horizontal = 0,
            Vertical
        }
    }
}
