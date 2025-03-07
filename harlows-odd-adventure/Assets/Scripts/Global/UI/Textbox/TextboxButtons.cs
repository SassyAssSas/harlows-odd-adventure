using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    public class TextboxButtons : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [Header("Buttons")]
        [SerializeField]
        private TextButton _topLeftButton;

        [SerializeField]
        private TextButton _topRightButton;

        [SerializeField]
        private TextButton _middleLeftButton;

        [SerializeField]
        private TextButton _middleRightButton;

        [SerializeField]
        private TextButton _bottomLeftButton;

        [SerializeField]
        private TextButton _bottomRightButton;

        [Header("Extras")]
        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private HorizontalPageDisplay _horizontalPageDisplay;

        [SerializeField]
        private VerticalPageDisplay _verticalPageDisplay;

        private TextButton[,] buttons;

        private const int Width = 2;
        private const int Height = 3;

        private static readonly Vector2 SoulOffset = new Vector2(8f, -1f);

        private InputService input;

        private void Awake() {
            input = new();

            buttons = new TextButton[Width, Height] {
                { _topLeftButton, _middleLeftButton, _bottomLeftButton },
                { _topRightButton, _middleRightButton, _bottomRightButton }
            };
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }
        
        public IEnumerator<Routine> SelectButtonRoutine(
            HeapContainer<bool> confirmedSelection,
            HeapContainer<Vector2Int> selectedId,
            PageMode pageMode,
            CancellationToken cancellationToken = default,
            bool canCancel = true,
            Func<Vector2Int, CustomSound> customSounds = null,
            params TextboxPage[] pages
        ) {
            PageDisplay pageDisplay = pageMode switch {
                PageMode.Horizontal => _horizontalPageDisplay,
                PageMode.Vertical => _verticalPageDisplay,

                _ => throw new NotImplementedException($"Unhandled case: {pageMode}")
            };
        
            if (pages.Length > 1) {
                pageDisplay.gameObject.SetActive(true);
                pageDisplay.SetDotsAmount(pages.Length);

                pageDisplay.SelectDot(0);
            }

            Assert.IsTrue(IsAnyNotNull(pages), "You didn't select any buttons for this action.");

            var currentPageId = 0;
            var currentButtonId = new Vector2Int();

            // Selecting the first selected button. Prioritizing left side
            for (int y = 0; y < Height; y++) {
                var selected = false;

                for (int x = 0; x < Width; x++) {
                    if (pages[0][x, y] != null) {
                        currentButtonId = new Vector2Int(x, y);
                        selected = true;

                        break;
                    }
                }

                if (selected) {
                    break;
                }
            }

            var previousPageId = currentPageId;
            var previousButtonId = currentButtonId;

            // Activating chosen buttons
            for (int y = 0; y < Height; y++) {
                for (int x = 0; x < Width; x++) {
                    if (pages[0][x, y] != null) {
                        buttons[x, y].gameObject.SetActive(true);
                        buttons[x, y].Text  = pages[0][x, y];
                    }
                }
            }

            buttons[currentButtonId.x, currentButtonId.y].Selected = true;

            _soul.gameObject.SetActive(true);
            _soul.anchoredPosition = buttons[currentButtonId.x, currentButtonId.y].RectTransform.anchoredPosition + SoulOffset;

            input.Enable();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                // Confirm
                if (input.Player.Z.WasPressedThisFrame()) {
                    confirmedSelection.Value = true;
                    selectedId.Value = currentButtonId;

                    PlaySelectSound(customSounds, currentButtonId);
                    break;
                }

                // Cancel
                if (canCancel && input.Player.X.WasPressedThisFrame()) {
                    confirmedSelection.Value = false;

                    break;
                }

                // Move
                if (input.Player.MoveRight.WasPressedThisFrame()) {
                    switch (pageMode) {
                        case PageMode.Horizontal: {
                            var result = GetHorizontalMovementId(pages, currentButtonId, currentPageId, true);

                            currentButtonId = result.buttonId;
                            currentPageId = result.pageId;
                            break;
                        }
                        case PageMode.Vertical: {
                            var buttonId = GetHorizontalMovementId(pages[currentPageId], currentButtonId, true);

                            currentButtonId = buttonId;
                            break;
                        }
                        default:
                            throw new System.NotImplementedException();
                    }    
                }

                if (input.Player.MoveLeft.WasPressedThisFrame()) {
                    switch (pageMode) {
                        case PageMode.Horizontal: {
                            var result = GetHorizontalMovementId(pages, currentButtonId, currentPageId, false);

                            currentButtonId = result.buttonId;
                            currentPageId = result.pageId;
                            break;
                        }
                        case PageMode.Vertical: {
                            var buttonId = GetHorizontalMovementId(pages[currentPageId], currentButtonId, false);

                            currentButtonId = buttonId;
                            break;
                        }
                        default:
                            throw new System.NotImplementedException();
                    }
                }

                if (input.Player.MoveUp.WasPressedThisFrame()) {
                    switch (pageMode) {
                        case PageMode.Horizontal: {
                            var targetId = GetVerticalMovementId(pages[currentPageId], currentButtonId, true);

                            currentButtonId = targetId;
                            break;
                        }
                        case PageMode.Vertical: {
                            var result = GetVerticalMovementId(pages, currentButtonId, currentPageId, true);
                            
                            currentButtonId = result.buttonId;
                            currentPageId = result.pageId;
                            break;
                        }
                        default:
                            throw new System.NotImplementedException();
                    }
                }

                if (input.Player.MoveDown.WasPressedThisFrame()) {
                    switch (pageMode) {
                        case PageMode.Horizontal: {
                            var targetId = GetVerticalMovementId(pages[currentPageId], currentButtonId, false);

                            currentButtonId = targetId;
                            break;
                        }
                        case PageMode.Vertical: {
                            var result = GetVerticalMovementId(pages, currentButtonId, currentPageId, false);

                            currentButtonId = result.buttonId;
                            currentPageId = result.pageId;
                            break;
                        }
                        default:
                            throw new System.NotImplementedException();
                    }
                }

                if (currentButtonId != previousButtonId) {
                    buttons[previousButtonId.x, previousButtonId.y].Selected = false;
                    buttons[currentButtonId.x, currentButtonId.y].Selected = true;

                    _soul.anchoredPosition = buttons[currentButtonId.x, currentButtonId.y].RectTransform.anchoredPosition + SoulOffset;

                    if (currentPageId != previousPageId) {
                        pageDisplay.SelectDot(currentPageId);

                        for (int y = 0; y < Height; y++) {
                            for (int x = 0; x < Width; x++) {
                                if (pages[currentPageId][x, y] != null) {
                                    buttons[x, y].gameObject.SetActive(true);
                                    buttons[x, y].Text = pages[currentPageId][x, y];
                                }
                                else {
                                    buttons[x, y].gameObject.SetActive(false);
                                }
                            }
                        }
                    }

                    _audioPlayer.PlayOneShot("sfx-menu-move");
                }

                previousButtonId = currentButtonId;
                previousPageId = currentPageId;
            }

            // Deactivating chosen buttons
            for (int y = 0; y < Height; y++) {
                for (int x = 0; x < Width; x++) {
                    if (pages[currentPageId][x, y] != null) {
                        buttons[x, y].gameObject.SetActive(false);
                    }
                }
            }

            buttons[currentButtonId.x, currentButtonId.y].Selected = false;

            _soul.gameObject.SetActive(false);
            pageDisplay.gameObject.SetActive(false);
        }

        private void PlaySelectSound(Func<Vector2Int, CustomSound> customSounds, Vector2Int contentId) {
            if (customSounds == null) {
                _audioPlayer.PlayOneShot("sfx-menu-select");
                return;
            }

            var customSound = customSounds.Invoke(contentId);

            if (customSound.HasSound) {
                var soundName = customSound.PlayDefaultSound
                    ? "sfx-menu-select"
                    : customSound.SoundConfig.Name;

                _audioPlayer.PlayOneShot(soundName);
            }
        }

        private (Vector2Int buttonId, int pageId) GetHorizontalMovementId(TextboxPage[] pages, Vector2Int currentButtonId, int currentPageId, bool moveRight) {
            var direction = moveRight ? Vector2Int.right : Vector2Int.left;
            var targetPosition = currentButtonId.But(x: currentButtonId.x + Width * currentPageId) + direction;

            var targetPageId = Mathf.FloorToInt((float)targetPosition.x / Width);
            var targetButtonId = targetPosition.But(x: targetPosition.x % Width);

            if (targetPageId < 0 || targetPageId == pages.Length) {
                targetPageId = currentPageId;
                targetButtonId = currentButtonId;
            }
            else if (pages[targetPageId][targetButtonId.x, targetButtonId.y] == null) { // Disabled button
                var options = new List<int>(2);

                for (int y = 0; y < Height; y++) {
                    if (pages[targetPageId][targetButtonId.x, y] != null) {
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

                    targetButtonId.y = closestOption;
                }
                else {
                    targetButtonId = currentButtonId;
                }
            }

            return (targetButtonId, targetPageId);
        }

        private Vector2Int GetHorizontalMovementId(TextboxPage page, Vector2Int currentButtonId, bool moveRight) {
            var direction = moveRight ? Vector2Int.right : Vector2Int.left;
            var targetId = currentButtonId + direction;

            if (targetId.x < 0 || targetId.x == Width) { // Out of bounds
                targetId = currentButtonId;
            }
            else if (page[targetId.x, targetId.y] == null) { // Missing button
                var options = new List<int>(2);

                for (int y = Height - 1; y > 0; y--) {
                    if (page[targetId.x, y] != null) {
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

        private (Vector2Int buttonId, int pageId) GetVerticalMovementId(TextboxPage[] pages, Vector2Int currentButtonId, int currentPageId, bool moveUp) {
            var direction = moveUp ? Vector2Int.down : Vector2Int.up;// Inverted since upper buttons have lower indexes
            var targetPosition = currentButtonId.But(y: currentButtonId.y + Height * currentPageId) + direction;

            var targetPageId = Mathf.FloorToInt((float)targetPosition.y / Height);
            var targetButtonId = targetPosition.But(y: targetPosition.y % Height);

            if (targetPageId < 0 || targetPageId == pages.Length) {
                targetPageId = currentPageId;
                targetButtonId = currentButtonId;
            }
            else if (pages[targetPageId][targetButtonId.x, targetButtonId.y] == null) { // Missing button
                var selectedNewTarget = false;

                for (int x = 0; x < Width; x++) {
                    if (pages[targetPageId][x, targetButtonId.y] != null) {
                        targetButtonId.x = x;
                        selectedNewTarget = true;

                        break;
                    }
                }

                if (!selectedNewTarget) {
                    targetButtonId = currentButtonId;
                }
            }

            return (targetButtonId, targetPageId);
        }

        private Vector2Int GetVerticalMovementId(TextboxPage page, Vector2Int currentButtonId, bool moveUp) {
            var direction = moveUp ? Vector2Int.down : Vector2Int.up; // Inverted since upper buttons have lower indexes
            var targetId = currentButtonId + direction;

            if (targetId.y < 0 || targetId.y == Height) { // Out of bounds
                targetId = currentButtonId;
            }
            else if (page[targetId.x, targetId.y] == null) { // Missing button
                var selectedNewTarget = false;

                for (int x = 0; x < Width; x++) {
                    if (page[x, targetId.y] != null) {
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

        private bool IsAnyNotNull(TextboxPage[] pages) {
            foreach (var page in pages) {
                var pageHasButtons = false;

                foreach (var button in page) {
                    if (button != null) {
                        pageHasButtons = true;

                        break;
                    }
                }

                if (!pageHasButtons) {
                    return false;
                }
            }

            return true;
        }
    }
}
