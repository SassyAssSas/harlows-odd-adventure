using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class TextboxButtons : MonoBehaviour {
        [Header("Services")]
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [Header("Buttons")]
        [SerializeField]
        private TextboxButton _topLeftButton;

        [SerializeField]
        private TextboxButton _topRightButton;

        [SerializeField]
        private TextboxButton _middleLeftButton;

        [SerializeField]
        private TextboxButton _middleRightButton;

        [SerializeField]
        private TextboxButton _bottomLeftButton;

        [SerializeField]
        private TextboxButton _bottomRightButton;

        [Header("Extras")]
        [SerializeField]
        private RectTransform _soul;

        private TextboxButton[,] buttons;

        private const int Width = 2;
        private const int Height = 3;

        private static readonly Vector2 SoulOffset = new Vector2(-117f, 0f);

        private InputService input;

        private void Awake() {
            input = new();

            buttons = new TextboxButton[Width, Height] {
                { _bottomLeftButton, _middleLeftButton, _topLeftButton },
                { _bottomRightButton, _middleRightButton, _topRightButton}
            };
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public IEnumerator<Routine> SelectButtonRoutine(
            HeapContainer<bool> confirmedSelection, HeapContainer<Vector2Int> selectedId, CancellationToken cancellationToken,
            string topLeft = null, string topRight = null,
            string middleLeft = null, string middleRight = null,
            string bottomLeft = null, string bottomRight = null
        ) {
            var chosenButtons = new string[Width, Height] {
                { bottomLeft, middleLeft, topLeft },
                { bottomRight, middleRight, topRight }
            };

            Assert.IsTrue(IsAnyNotNull(chosenButtons), "You didn't select any buttons for this action.");

            var currentButtonId = new Vector2Int();

            // Selecting the first selected button. Prioritizing left side
            for (int y = Height - 1; y > 0; y--) {
                var selected = false;

                for (int x = 0; x < Width; x++) {
                    if (chosenButtons[x, y] != null) {
                        currentButtonId = new Vector2Int(x, y);
                        selected = true;
                        break;
                    }
                }

                if (selected) {
                    break;
                }
            }

            var previousButtonId = currentButtonId;

            // Activating chosen buttons
            for (int y = 0; y < Height; y++) {
                for (int x = 0; x < Width; x++) {
                    if (chosenButtons[x, y] != null) {
                        buttons[x, y].gameObject.SetActive(true);
                        buttons[x, y].SetText(chosenButtons[x, y]);
                    }
                }
            }

            buttons[currentButtonId.x, currentButtonId.y].SetSelected(true);

            _soul.gameObject.SetActive(true);
            _soul.anchoredPosition = buttons[currentButtonId.x, currentButtonId.y].RectTransform.anchoredPosition + SoulOffset;

            input.Enable();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                // Confirm
                if (input.Player.Z.WasPressedThisFrame()) {
                    confirmedSelection.Value = true;
                    selectedId.Value = currentButtonId;

                    _audioPlayer.PlayOneShot("sfx", "menu-select");

                    break;
                }

                // Cancel
                if (input.Player.X.WasPressedThisFrame()) {
                    confirmedSelection.Value = false;

                    break;
                }

                // Move
                if (input.Player.MoveRight.WasPressedThisFrame()) {
                    var targetId = GetHorizontalMovementId(currentButtonId, chosenButtons, true); ;

                    currentButtonId = targetId;
                }

                if (input.Player.MoveLeft.WasPressedThisFrame()) {
                    var targetId = GetHorizontalMovementId(currentButtonId, chosenButtons, false);

                    currentButtonId = targetId;
                }

                if (input.Player.MoveUp.WasPressedThisFrame()) {
                    var targetId = GetVerticalMovementId(currentButtonId, chosenButtons, true);

                    currentButtonId = targetId;
                }

                if (input.Player.MoveDown.WasPressedThisFrame()) {
                    var targetId = GetVerticalMovementId(currentButtonId, chosenButtons, false);

                    currentButtonId = targetId;
                }

                if (currentButtonId != previousButtonId) {
                    buttons[previousButtonId.x, previousButtonId.y].SetSelected(false);
                    buttons[currentButtonId.x, currentButtonId.y].SetSelected(true);

                    _soul.anchoredPosition = buttons[currentButtonId.x, currentButtonId.y].RectTransform.anchoredPosition + SoulOffset;

                    _audioPlayer.PlayOneShot("sfx", "menu-move");
                }

                previousButtonId = currentButtonId;
            }

            // Deactivating chosen buttons
            for (int y = 0; y < Height; y++) {
                for (int x = 0; x < Width; x++) {
                    if (chosenButtons[x, y] != null) {
                        buttons[x, y].gameObject.SetActive(false);
                    }
                }
            }

            buttons[currentButtonId.x, currentButtonId.y].SetSelected(false);

            _soul.gameObject.SetActive(false);
        }

        private Vector2Int GetHorizontalMovementId(Vector2Int currentButtonId, string[,] chosenButtons, bool moveRight) {
            var direction = moveRight ? Vector2Int.right : Vector2Int.left;
            var targetId = currentButtonId + direction;

            if (targetId.x < 0 || targetId.x == Width) { // Out of bounds
                targetId = currentButtonId;
            }
            else if (chosenButtons[targetId.x, targetId.y] == null) { // Missing button
                var options = new List<int>(2);

                for (int y = Height - 1; y > 0; y--) {
                    if (chosenButtons[targetId.x, y] != null) {
                        options.Add(y);
                    }
                }

                if (options.Count > 0) {
                    var shortestDistance = float.PositiveInfinity;
                    var closestOption = 0;

                    foreach (var option in options) {
                        var distance = Mathf.Abs(currentButtonId.y - option);

                        if (distance < shortestDistance) {
                            closestOption = option;
                        }
                    }

                    targetId.y = closestOption;
                }
                else {
                    targetId = currentButtonId;
                }
            }

            return targetId;
        }

        private Vector2Int GetVerticalMovementId(Vector2Int currentButtonId, string[,] chosenButtons, bool moveUp) {
            var direction = moveUp ? Vector2Int.up : Vector2Int.down;
            var targetId = currentButtonId + direction;

            if (targetId.y < 0 || targetId.y == Height) { // Out of bounds
                targetId = currentButtonId;
            }
            else if (chosenButtons[targetId.x, targetId.y] == null) { // Missing button
                var selectedNewTarget = false;

                for (int x = 0; x < Width; x++) {
                    if (chosenButtons[x, targetId.y] != null) {
                        targetId.x = x;
                        selectedNewTarget = true;

                        break;
                    }
                }

                if (!selectedNewTarget) {
                    targetId = currentButtonId;
                }
            }

            return targetId;
        }

        private bool IsAnyNotNull(string[,] items) {
            foreach (var item in items) {
                if (item != null) {
                    return true;
                }
            }

            return false;
        }
    }
}
