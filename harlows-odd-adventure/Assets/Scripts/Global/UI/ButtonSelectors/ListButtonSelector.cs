using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(CanvasGroup))]
    public class ListButtonSelector : MonoBehaviour, IButtonSelector {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;
        protected CanvasGroup CanvasGroup => _canvasGroup;

        [SerializeField]
        protected MenuButton[] _buttons;

        [SerializeField]
        protected Navigation _navigation;

        [SerializeField]
        private Key _cancelKey = Key.X;

        [SerializeField]
        private bool _cyclable;

        [SerializeField]
        protected Vector2 _selectionMarkerOffset;

        [SerializeField]
        protected RectTransform _selectionMarker;

        [SerializeField]
        protected PageDisplay _pageDisplay;

        [SerializeField]
        private string _selectSoundName = "sfx-menu-select";
        public string SelectSoundName {
            get => _selectSoundName;
            set => _selectSoundName = value;
        }

        [SerializeField]
        private string _moveSoundName = "sfx-menu-move";
        public string MoveSoundName {
            get => _moveSoundName;
            set => _moveSoundName = value;
        }

        [SerializeField]
        private string _blockSoundName = "sfx-hurt";
        public string BlockSoundName {
            get => _blockSoundName;
            set => _blockSoundName = value;
        }
        
        private AudioPlayer _audioPlayer;

        private int _contentSourceLength;
        private Action<int, MenuButton> _bindItem;
        private Func<int, CustomSound> _customSounds;

        private InputService input;

        private bool setButtonContent;

        [Inject]
        public void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        protected virtual void Awake() {
            input = new();

            if (!setButtonContent) {
                _contentSourceLength = _buttons.Length;
            }
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public virtual void Hide() {
            CanvasGroup.alpha = 0f;
        }

        public virtual void ShowPreview() {
            CanvasGroup.alpha = 0.25f;
        }

        public virtual void Show() {
            CanvasGroup.alpha = 1f;
        }

        public void DeselectAllButtons() {
            foreach (var button in _buttons) {
                button.Selected = false;
            }
        }

        public virtual void SetButtonsContent(int sourceLength, Action<int, MenuButton> bindItem, Func<int, CustomSound> customSounds = null) {
            setButtonContent = true;

            _contentSourceLength = sourceLength;
            _bindItem = bindItem;
            _customSounds = customSounds;

            BindButtonsContent(0);

            if (_pageDisplay != null) {
                if (_contentSourceLength > _buttons.Length) {
                    _pageDisplay.gameObject.SetActive(true);

                    _pageDisplay.SetDotsAmount(Mathf.CeilToInt((float)_contentSourceLength / _buttons.Length));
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

            var offset = page * _buttons.Length;

            for (int i = 0; i < _buttons.Length; i++) {
                if (i + offset < _contentSourceLength) {
                    _buttons[i].gameObject.SetActive(true);
                    _bindItem.Invoke(i + offset, _buttons[i]);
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

            var currentButtonId = currentContentId % _buttons.Length;
            var previousButtonId = currentButtonId;

            var currentPage = Mathf.FloorToInt(currentContentId / _buttons.Length);
            var previousPage = currentPage;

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
                        _audioPlayer.PlayOneShot(BlockSoundName);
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
                    if (_cyclable) {
                        currentContentId = currentContentId + 1 >= _contentSourceLength
                            ? 0
                            : currentContentId + 1;
                    }
                    else {
                        currentContentId = Mathf.Clamp(currentContentId + 1, 0, _contentSourceLength - 1);
                    }
                }

                if (WasBackwardButtonPressedThisFrame()) {
                    if (_cyclable) {
                        currentContentId = currentContentId - 1 < 0
                            ? _contentSourceLength - 1
                            : currentContentId - 1;
                    }
                    else {
                        currentContentId = Mathf.Clamp(currentContentId - 1, 0, _contentSourceLength - 1);
                    }
                }

                if (currentContentId != previousContentId) {
                    currentButtonId = currentContentId % _buttons.Length;
                    currentPage = Mathf.FloorToInt(currentContentId / _buttons.Length);

                    _buttons[currentButtonId].Selected = true;
                    _buttons[previousButtonId].Selected = false;

                    if (currentPage != previousPage) {
                        if (_pageDisplay != null) {
                            _pageDisplay.SelectDot(currentPage);
                        }

                        BindButtonsContent(currentPage);

                        previousPage = currentPage;
                    } 

                    _audioPlayer.PlayOneShot(MoveSoundName);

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
                _audioPlayer.PlayOneShot(SelectSoundName);
                return;
            }

            var customSound = _customSounds.Invoke(contentId);

            if (customSound.HasSound) {
                var soundName = customSound.PlayDefaultSound
                    ? SelectSoundName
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
