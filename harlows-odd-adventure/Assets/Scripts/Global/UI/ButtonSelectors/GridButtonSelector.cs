using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(CanvasGroup))]
    public class GridButtonSelector : MonoBehaviour, IButtonSelector {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;
        protected CanvasGroup CanvasGroup => _canvasGroup;
        
        [SerializeField]
        private Vector2Int _gridSize;

        [SerializeField]
        private MenuButton[] _buttons;

        [SerializeField]
        private Key _cancelKey;

        [SerializeField]
        private Vector2 _selectionMarkerOffset;

        [SerializeField]
        private RectTransform _selectionMarker;

        [SerializeField]
        private PageDisplay _horizontalPageDisplay;

        [SerializeField]
        private PageDisplay _verticalPageDisplay;

        [SerializeField]
        private SoundConfig _selectSound;
        public SoundConfig SelectSound {
            get => _selectSound;
            set => _selectSound = value;
        }

        [SerializeField]
        private SoundConfig _moveSound;
        public SoundConfig MoveSound {
            get => _moveSound;
            set => _moveSound = value;
        }

        [SerializeField]
        private SoundConfig _blockSound;
        public SoundConfig BlockSound {
            get => _blockSound;
            set => _blockSound = value;
        }

        private int Area => _gridSize.x * _gridSize.y;

        private InputService input;

        private PageDisplay pageDisplay;
        private MenuButton[][] gridButtons;

        private AudioPlayer _audioPlayer;

        private int _contentSourceLength;
        private Action<int, MenuButton> _bindItem;
        private Func<int, CustomSound> _customSounds;
        private Navigation _navigation;
        private FloatDirection _floatDirection;

        [Inject]
        public void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();

            gridButtons = new MenuButton[_gridSize.x][];

            for (int x = 0; x < _gridSize.x; x++) {
                gridButtons[x] = new MenuButton[_gridSize.y];
            }

            for (int i = 0; i < _buttons.Length; i++) {
                var pair = ContentIdToPageIdButtonIdPair(i);

                gridButtons[pair.ButtonId.x][pair.ButtonId.y] = _buttons[i];
            }
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        private void OnValidate() {
            Array.Resize(ref _buttons, Area);
        }

        public void Hide() {
            CanvasGroup.alpha = 0f;
        }

        public void ShowPreview() {
            CanvasGroup.alpha = 0.25f;
        }

        public void Show() {
            CanvasGroup.alpha = 1f;
        }

        public void SetNavigation(Navigation navigation) {
            _navigation = navigation;

            UpdatePageDisplay();
        }

        public void SetFloat(FloatDirection floatDirection) {
            _floatDirection = floatDirection;
        }

        public void DeselectAllButtons() {
            foreach (var button in _buttons) {
                button.Selected = false;
            }
        }

        public void SetButtonsContent(int sourceLength, Action<int, MenuButton> bindItem, Func<int, CustomSound> customSounds = null) {
            _contentSourceLength = sourceLength;
            _bindItem = bindItem;
            _customSounds = customSounds;

            BindButtonsContent(0);

            UpdatePageDisplay();
        }

        private void BindButtonsContent(int page) {
            if (_bindItem == null) {
                return;
            }

            for (int i = 0; i < Area; i++) {
                var contentId = page * Area + i;
                var pair = ContentIdToPageIdButtonIdPair(contentId);

                if (contentId < _contentSourceLength) {
                    gridButtons[pair.ButtonId.x][pair.ButtonId.y].gameObject.SetActive(true);
                    _bindItem.Invoke(contentId, gridButtons[pair.ButtonId.x][pair.ButtonId.y]);
                }
                else {
                    gridButtons[pair.ButtonId.x][pair.ButtonId.y].gameObject.SetActive(false);
                }
            }
        }

        private void UpdatePageDisplay() {
            pageDisplay = _navigation == Navigation.Horizontal
               ? _horizontalPageDisplay
               : _verticalPageDisplay;

            if (_contentSourceLength > Area) {
                pageDisplay.gameObject.SetActive(true);

                pageDisplay.SetDotsAmount(Mathf.CeilToInt((float)_contentSourceLength / Area));
            }
            else {
                pageDisplay.gameObject.SetActive(false);
            }
        }

        public IEnumerator<Routine> SelectButtonRoutine(
            HeapContainer<bool> confirmedSelection,
            HeapContainer<int> selectedContentId,
            CancellationToken cancellationToken = default,
            Action<int, int> onButtonSwitch = null,
            Func<int, bool> blockSelectionCondition = null,
            bool canBeCancelled = true,
            bool hideMarkerAfterSelection = true,
            bool hideSelfAfterConfirm = false,
            bool keepButtonSelectedOnConfirm = false,
            bool hideSelfAfterSelection = false,
            bool canConfirm = true
        ) {
            Show();

            var currentContentId = selectedContentId.Value;
            var previousContentId = currentContentId;

            var currentPageButtonId = ContentIdToPageIdButtonIdPair(currentContentId);
            var previousPageButtonId = currentPageButtonId;

            BindButtonsContent(currentPageButtonId.PageId);

            if (pageDisplay != null) {
                pageDisplay.SelectDot(currentPageButtonId.PageId);
            }
            
            _selectionMarker.gameObject.SetActive(true);

            _selectionMarker.anchoredPosition = gridButtons[currentPageButtonId.ButtonId.x][currentPageButtonId.ButtonId.y].RectTransform.anchoredPosition + _selectionMarkerOffset;
            gridButtons[currentPageButtonId.ButtonId.x][currentPageButtonId.ButtonId.y].Selected = true;

            input.Enable();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                // Cancel
                if (canBeCancelled && WasCancelButtonPressedThisFrame()) {
                    confirmedSelection.Value = false;

                    if (pageDisplay != null) {
                        pageDisplay.SelectDot(0);
                    }

                    break;
                }

                // Select
                if (input.Player.Z.WasPressedThisFrame() && canConfirm) {
                    if (blockSelectionCondition?.Invoke(currentContentId) ?? false) {
                        _audioPlayer.PlayOneShot(BlockSound.Name);
                    }
                    else {
                        confirmedSelection.Value = true;
                        selectedContentId.Value = currentContentId;

                        PlaySelectSound(currentContentId);
                        break;
                    }
                }

                // Move
                if (input.Player.MoveRight.WasPressedThisFrame()) {
                    currentPageButtonId = GetHorizontalMovementId(currentPageButtonId, true);
                }

                if (input.Player.MoveLeft.WasPressedThisFrame()) {
                    currentPageButtonId = GetHorizontalMovementId(currentPageButtonId, false);
                }

                if (input.Player.MoveUp.WasPressedThisFrame()) {
                    currentPageButtonId = GetVerticalMovementId(currentPageButtonId, true);
                }

                if (input.Player.MoveDown.WasPressedThisFrame()) {
                    currentPageButtonId = GetVerticalMovementId(currentPageButtonId, false);
                }

                if (currentPageButtonId != previousPageButtonId) {
                    gridButtons[currentPageButtonId.ButtonId.x][currentPageButtonId.ButtonId.y].Selected = true;
                    gridButtons[previousPageButtonId.ButtonId.x][previousPageButtonId.ButtonId.y].Selected = false;

                    if (currentPageButtonId.PageId != previousPageButtonId.PageId) {
                        if (pageDisplay != null) {
                            pageDisplay.SelectDot(currentPageButtonId.PageId);
                        }

                        BindButtonsContent(currentPageButtonId.PageId);
                    }

                    _audioPlayer.PlayOneShot(MoveSound.Name);

                    currentContentId = PageIdButtonIdPairToContentId(currentPageButtonId);

                    onButtonSwitch?.Invoke(previousContentId, currentContentId);

                    _selectionMarker.anchoredPosition = gridButtons[currentPageButtonId.ButtonId.x][currentPageButtonId.ButtonId.y].RectTransform.anchoredPosition + _selectionMarkerOffset;

                    previousPageButtonId = currentPageButtonId;
                }

                previousContentId = currentContentId;
            }

            gridButtons[currentPageButtonId.ButtonId.x][currentPageButtonId.ButtonId.y].Selected = keepButtonSelectedOnConfirm && confirmedSelection.Value;

            if (hideMarkerAfterSelection) {
                _selectionMarker.gameObject.SetActive(false);
            }

            if (hideSelfAfterSelection || (confirmedSelection && hideSelfAfterConfirm)) {
                Hide();
            }

            input.Disable();
        }

        private void PlaySelectSound(int contentId) {
            if (_customSounds == null) {
                _audioPlayer.PlayOneShot(SelectSound.Name);
                return;
            }

            var customSound = _customSounds.Invoke(contentId);

            if (customSound.HasSound) {
                var soundName = customSound.PlayDefaultSound
                    ? SelectSound.Name
                    : customSound.SoundConfig.Name;

                _audioPlayer.PlayOneShot(soundName);
            }
        }

        private int PageIdButtonIdPairToContentId(PageIdButtonIdPair pair) {
            return pair.PageId * Area +pair.ButtonId.x + pair.ButtonId.y * _gridSize.x;
        }

        private PageIdButtonIdPair ContentIdToPageIdButtonIdPair(int contentId) {
            var pageId = contentId / Area;
            var buttonId = _floatDirection switch {
                FloatDirection.Top => new Vector2Int(contentId % _gridSize.x, Mathf.FloorToInt(contentId % Area / _gridSize.x)),
                FloatDirection.Left => new Vector2Int(Mathf.FloorToInt(contentId % Area / _gridSize.y), contentId % _gridSize.y),
                _ => throw new NotImplementedException($"Unhandled case: {_floatDirection}"),
            };

            return new PageIdButtonIdPair(pageId, buttonId);
        }

        private bool WasCancelButtonPressedThisFrame() {
            if (!input.Player.enabled) {
                Debug.LogWarning("Called WasCancelButtonPressedThisFrame() but input is disabled.");

                return false;
            }

            return (_cancelKey.HasFlag(Key.X) && input.Player.X.WasPressedThisFrame()) ||
                   (_cancelKey.HasFlag(Key.C) && input.Player.C.WasPressedThisFrame());
        }

        private PageIdButtonIdPair GetHorizontalMovementId(PageIdButtonIdPair currentPageButtonId, bool moveRight) {
            var direction = moveRight ? Vector2Int.right : Vector2Int.left;

            var targetPageButtonId = MovePageIdButtonIdPair(currentPageButtonId, direction);
            var targetContentId = PageIdButtonIdPairToContentId(targetPageButtonId);

            if (targetContentId < 0) {
                return currentPageButtonId;
            }

            if (targetContentId < _contentSourceLength) {
                return targetPageButtonId;
            }
            else /* if (_navigation == Navigation.Horizontal) */{
                var options = new List<PageIdButtonIdPair>(_gridSize.y);

                for (int y = 0; y < _gridSize.y; y++) {
                    var optionPageButtonId = targetPageButtonId;
                    optionPageButtonId.ButtonId = optionPageButtonId.ButtonId.But(y: y);

                    var optionContentId = PageIdButtonIdPairToContentId(optionPageButtonId);

                    if (optionContentId < _contentSourceLength) {
                        options.Add(optionPageButtonId);
                    }
                }

                if (options.Count > 0) {
                    var closestOption = options[0];
                    var shortestVerticalDistance = float.PositiveInfinity;

                    foreach (var option in options) {
                        var verticalDistance = Mathf.Abs(currentPageButtonId.ButtonId.y - option.ButtonId.y);

                        if (verticalDistance < shortestVerticalDistance) {
                            closestOption = option;
                            shortestVerticalDistance = verticalDistance;
                        }
                    }

                    return closestOption;
                }
            }

            return currentPageButtonId;
        }

        private PageIdButtonIdPair GetVerticalMovementId(PageIdButtonIdPair currentPageButtonId, bool moveUp) {
            var direction = moveUp ? Vector2Int.down : Vector2Int.up; // Inversed since greater Y values are lower on the grid

            var targetPageButtonId = MovePageIdButtonIdPair(currentPageButtonId, direction);
            var targetContentId = PageIdButtonIdPairToContentId(targetPageButtonId);
            
            if (targetContentId < 0) {
                return currentPageButtonId;
            }

            if (targetContentId < _contentSourceLength) {
                return targetPageButtonId;
            }
            else /* if (_navigation == Navigation.Vertical)*/ {
                var options = new List<PageIdButtonIdPair>(_gridSize.x);

                for (int x = 0; x < _gridSize.x; x++) {
                    var optionPageButtonId = targetPageButtonId;
                    optionPageButtonId.ButtonId = optionPageButtonId.ButtonId.But(x: x);

                    var optionContentId = PageIdButtonIdPairToContentId(optionPageButtonId);

                    if (optionContentId < _contentSourceLength) {
                        options.Add(optionPageButtonId);
                    }
                }

                if (options.Count > 0) {
                    var closestOption = options[0];
                    var shortestHorizontalDistance = float.PositiveInfinity;

                    foreach (var option in options) {
                        var horizontalDistance = Mathf.Abs(currentPageButtonId.ButtonId.x - option.ButtonId.x);

                        if (horizontalDistance < shortestHorizontalDistance) {
                            closestOption = option;
                            shortestHorizontalDistance = horizontalDistance;
                        }
                    }

                    return closestOption;
                }
            }

            return currentPageButtonId;
        }

        private PageIdButtonIdPair MovePageIdButtonIdPair(PageIdButtonIdPair pageButtonIdPair, Vector2Int direction) {
            var newPair = pageButtonIdPair;
            var targetButtonId = pageButtonIdPair.ButtonId + direction;

            if (_navigation == Navigation.Horizontal) {
                if (targetButtonId.x >= _gridSize.x) {
                    newPair.PageId++;
                    newPair.ButtonId = newPair.ButtonId.But(x: 0);
                }
                else if (targetButtonId.x < 0) {
                    newPair.PageId--;
                    newPair.ButtonId = newPair.ButtonId.But(x: _gridSize.x - 1);
                }
                else {
                    newPair.ButtonId = newPair.ButtonId.But(x: targetButtonId.x);
                }

                if (targetButtonId.y >= 0 && targetButtonId.y < _gridSize.y) {
                    newPair.ButtonId = newPair.ButtonId.But(y: targetButtonId.y);
                }
            }
            else {
                if (targetButtonId.y >= _gridSize.y) {
                    newPair.PageId++;
                    newPair.ButtonId = newPair.ButtonId.But(y: 0);
                }
                else if (targetButtonId.y < 0) {
                    newPair.PageId--;
                    newPair.ButtonId = newPair.ButtonId.But(y: _gridSize.y - 1);
                }
                else {
                    newPair.ButtonId = newPair.ButtonId.But(y: targetButtonId.y);
                }

                if (targetButtonId.x >= 0 && targetButtonId.x < _gridSize.x) {
                    newPair.ButtonId = newPair.ButtonId.But(x: targetButtonId.x);
                }
            }

            return newPair;
        }

        private struct PageIdButtonIdPair {
            public int PageId { get; set; }
            public Vector2Int ButtonId { get; set; }

            public PageIdButtonIdPair(int pageId, Vector2Int buttonId) {
                PageId = pageId;
                ButtonId = buttonId;
            }

            public static bool operator ==(PageIdButtonIdPair a, PageIdButtonIdPair b) {
                return a.PageId == b.PageId && a.ButtonId == b.ButtonId;
            }

            public static bool operator !=(PageIdButtonIdPair a, PageIdButtonIdPair b) {
                return !(a == b);
            }

            public override readonly bool Equals(object obj) {
                return obj is PageIdButtonIdPair unboxed && unboxed == this;
            }

            public override readonly int GetHashCode() {
                return HashCode.Combine(PageId.GetHashCode(), ButtonId.GetHashCode());
            }

            public override readonly string ToString() {
                return $"PageId: {PageId} | ButtonId: {ButtonId}";
            }
        }

        public enum Navigation {
            Horizontal = 0,
            Vertical
        }

        public enum FloatDirection {
            Top = 0,
            Left
        }

        [Flags]
        private enum Key {
            X = 1,
            C = 2
        }
    }
}
