using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    public class ExtendListButtonSelector : MonoBehaviour, IButtonSelector {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;
        public CanvasGroup CanvasGroup => _canvasGroup;

        [SerializeField]
        protected MenuButton[] _buttons;

        [SerializeField]
        protected Navigation _navigation;

        [SerializeField]
        private Key _cancelKey = Key.X;

        [SerializeField]
        private RectTransform _selectionMarker;

        [SerializeField]
        private Vector2 _selectionMarkerOffset;

        [SerializeField]
        private PageDisplay _pageDisplay;

        [field: SerializeField]
        public SoundConfig SelectSound { get; private set; }

        [field: SerializeField]
        public SoundConfig MoveSound { get; private set; }

        [field: SerializeField]
        public SoundConfig BlockSound { get; private set; }
        
        private AudioPlayer _audioPlayer;

        private int _contentSourceLength;
        private Action<int, MenuButton> _bindItem;
        private Func<int, CustomSound> _customSounds;

        private InputService input;

        private bool setButtonContent;
        private int previousPage;
        private int currentPage;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();

            if (!setButtonContent) {
                _contentSourceLength = _buttons.Length;
            }
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public virtual void Show() {
            CanvasGroup.alpha = 1f;
        }

        public virtual void Hide() {
            CanvasGroup.alpha = 0f;
        }

        public virtual void ShowPreview() {
            CanvasGroup.alpha = 0.25f;
        }

        public void DeselectAllButtons() {
            foreach (var button in _buttons) {
                button.Selected = false;
            }
        }

        public void ResetSelector() {
            currentPage = 0;

            if (_pageDisplay != null && _contentSourceLength > 0) {
                _pageDisplay.SelectDot(currentPage);
            }
        }

        public void SetButtonsContent(int sourceLength, Action<int, MenuButton> bindItem, Func<int, CustomSound> customSounds = null) {
            setButtonContent = true;

            _contentSourceLength = sourceLength;
            _bindItem = bindItem;
            _customSounds = customSounds;

            BindButtonsContent(0);

            if (_pageDisplay != null) {
                if (_contentSourceLength > _buttons.Length) {
                    _pageDisplay.gameObject.SetActive(true);

                    var pagesAmount = _contentSourceLength - _buttons.Length + 1;

                    _pageDisplay.SetDotsAmount(pagesAmount);
                }
                else {
                    _pageDisplay.gameObject.SetActive(false);
                }
            }
        }

        private void BindButtonsContent(int page) {
            if (_bindItem == null) {
                return;
            }

            for (int i = 0; i < _buttons.Length; i++) {
                if (i + page < _contentSourceLength) {
                    _buttons[i].gameObject.SetActive(true);
                    _bindItem.Invoke(i + page, _buttons[i]);
                }
                else {
                    _buttons[i].gameObject.SetActive(false);
                }
            }
        }

        public IEnumerator<Routine> SelectButtonRoutine(
            HeapContainer<bool> confirmedSelection,
            HeapContainer<int> selectedContentId, 
            CancellationToken cancellationToken = default, 
            Action<int, int> onButtonSwitch = null, 
            Func<int, bool> blockSelectionCondition = null, 
            bool canBeCancelled = true,
            bool hideMarkerAfterConfirm = true, 
            bool hideSelfAfterConfirm = false, 
            bool keepButtonSelectedOnConfirm = false, 
            bool hideSelfAfterSelection = false,
            bool canConfirm = true
        ) {
            Show();

            var currentContentId = Mathf.Clamp(selectedContentId.Value, 0, _contentSourceLength - 1);
            var previousContentId = currentContentId;

            previousPage = currentPage;

            int currentButtonId = currentContentId - currentPage;
            var previousButtonId = currentButtonId;

            var activeButtonsAmount = 0;

            BindButtonsContent(currentPage);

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
                Debug.LogWarning("Buttons gameobjects are inactive.");
                yield break;
            }

            if (_pageDisplay != null) {
                _pageDisplay.SelectDot(currentPage);
            }

            _selectionMarker.gameObject.SetActive(true);

            _selectionMarker.anchoredPosition = _buttons[currentButtonId].RectTransform.anchoredPosition + _selectionMarkerOffset;
            _buttons[currentButtonId].Selected = true;

            input.Enable();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                // Cancel
                if (canBeCancelled && WasCancelButtonPressedThisFrame()) {
                    confirmedSelection.Value = false;

                    if (_pageDisplay != null) {
                        _pageDisplay.SelectDot(0);
                    }

                    BindButtonsContent(0);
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
                if (WasForwardButtonPressedThisFrame()) {
                    currentContentId = Mathf.Clamp(currentContentId + 1, 0, _contentSourceLength - 1);
                }

                if (WasBackwardButtonPressedThisFrame()) {
                    currentContentId = Mathf.Clamp(currentContentId - 1, 0, _contentSourceLength - 1);
                }

                if (currentContentId != previousContentId) {
                    if (currentContentId < currentPage) {
                        currentPage--;
                    }
                    else if (currentContentId > currentPage + _buttons.Length - 1) {
                        currentPage++;
                    }

                    currentButtonId = currentContentId - currentPage;

                    if (currentButtonId != previousButtonId) {
                        _buttons[previousButtonId].Selected = false;
                        _buttons[currentButtonId].Selected = true;
                    }

                    if (currentPage != previousPage) {
                        if (_pageDisplay != null) {
                            _pageDisplay.SelectDot(currentPage);
                        }

                        BindButtonsContent(currentPage);

                        previousPage = currentPage;
                    }

                    _audioPlayer.PlayOneShot(MoveSound.Name);

                    onButtonSwitch?.Invoke(previousContentId, currentContentId);

                    _selectionMarker.anchoredPosition = _buttons[currentButtonId].RectTransform.anchoredPosition + _selectionMarkerOffset;

                    previousButtonId = currentButtonId;
                }

                previousContentId = currentContentId;
            }

            _buttons[currentButtonId].Selected = keepButtonSelectedOnConfirm && confirmedSelection.Value;

            if (hideSelfAfterSelection || (confirmedSelection && hideSelfAfterConfirm)) {
                Hide();
            }

            if (confirmedSelection && hideMarkerAfterConfirm || !confirmedSelection) {
                _selectionMarker.gameObject.SetActive(false);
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

        private bool WasCancelButtonPressedThisFrame() {
            if (!input.Player.enabled) {
                Debug.LogWarning("Called WasCancelButtonPressedThisFrame() but input is disabled.");

                return false;
            }

            return (_cancelKey.HasFlag(Key.X) && input.Player.X.WasPressedThisFrame()) ||
                   (_cancelKey.HasFlag(Key.C) && input.Player.C.WasPressedThisFrame());
        }

        private bool WasForwardButtonPressedThisFrame() {
            if (!input.Player.enabled) {
                Debug.LogWarning("Called WasForwardButtonPressedThisFrame() but input is disabled.");

                return false;
            }

            return _navigation switch {
                Navigation.Horizontal => input.Player.MoveRight.WasPressedThisFrame(),
                Navigation.Vertical => input.Player.MoveDown.WasPressedThisFrame(),
                _ => throw new NotImplementedException($"Unhandled case: {_navigation}"),
            };
        }

        private bool WasBackwardButtonPressedThisFrame() {
            if (!input.Player.enabled) {
                Debug.LogWarning("Called WasBackwardButtonPressedThisFrame() but input is disabled.");

                return false;
            }

            return _navigation switch {
                Navigation.Horizontal => input.Player.MoveLeft.WasPressedThisFrame(),
                Navigation.Vertical => input.Player.MoveUp.WasPressedThisFrame(),
                _ => throw new NotImplementedException($"Unhandled case: {_navigation}"),
            };
        }

        protected enum Navigation {
            Horizontal = 0,
            Vertical
        }

        [Flags]
        protected enum Key {
            X = 1,
            C = 2
        }
    }
}
