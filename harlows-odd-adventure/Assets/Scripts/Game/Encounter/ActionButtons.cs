using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Windows;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class ActionButtons : MonoBehaviour {
        [Header("Services")]
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [Header("Buttons")]
        [SerializeField]
        private ActionButton _fightButton;

        [SerializeField]
        private ActionButton _skillButton;

        [SerializeField]
        private ActionButton _itemButton;

        [SerializeField]
        private ActionButton _defendButton;

        [SerializeField]
        private ActionButton _fleeButton;

        [Header("Extras")]
        [SerializeField]
        private RectTransform _soul;

        private InputService input;

        private ActionButton[] buttons;

        private static readonly Vector2 SoulOffset = new Vector2(-39.01f, 0f);

        public void Awake() {
            input = new();

            buttons = new ActionButton[] {
                _fightButton,
                _skillButton,
                _itemButton,
                _defendButton,
                _fleeButton
            };
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public IEnumerator<Routine> SelectButtonRoutine(HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            selectedId.Value = Mathf.Clamp(selectedId.Value, 0, buttons.Length - 1);

            var currentButtonId = selectedId.Value;
            var previousButtonId = currentButtonId;

            _soul.gameObject.SetActive(true);

            _soul.anchoredPosition = buttons[currentButtonId].RectTransform.anchoredPosition + SoulOffset;
            buttons[currentButtonId].SetSelected(true);

            input.Enable();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                // Select
                if (input.Player.Z.WasPressedThisFrame()) {
                    selectedId.Value = currentButtonId;

                    _audioPlayer.PlayOneShot("sfx", "menu-select");

                    break;
                }

                // Move
                if (input.Player.MoveRight.WasPressedThisFrame()) {
                    currentButtonId = GetNextButtonId(currentButtonId, buttons.Length);
                }

                if (input.Player.MoveLeft.WasPressedThisFrame()) {
                    currentButtonId = GetPreviousButtonId(currentButtonId, buttons.Length);
                }

                if (currentButtonId != previousButtonId) {
                    buttons[previousButtonId].SetSelected(false);
                    buttons[currentButtonId].SetSelected(true);

                    _soul.anchoredPosition = buttons[currentButtonId].RectTransform.anchoredPosition + SoulOffset;

                    _audioPlayer.PlayOneShot("sfx", "menu-move");
                }

                previousButtonId = currentButtonId;
            }

            _soul.gameObject.SetActive(false);

            input.Disable();

            buttons[currentButtonId].SetSelected(false);
        }

        private int GetNextButtonId(int id, int arrayLength) {
            if (id + 1 >= arrayLength) {
                return 0;
            }

            return id + 1;
        }

        private int GetPreviousButtonId(int id, int arrayLength) {
            if (id - 1 < 0) {
                return arrayLength - 1;
            }

            return id - 1;
        }
    }
}
