using System;
using UnityEngine;
using Zenject;

namespace Violoncello.Bluename {
    public class GridButtonSelector : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private MenuButton[][] _buttons;

        [SerializeField]
        private Navigation _navigation;


        [SerializeField]
        private Vector2 _selectionMarkerOffset;

        [SerializeField]
        private RectTransform _selectionMarker;

        [SerializeField]
        private PageDisplay _horizontalPageDisplay;

        [SerializeField]
        private PageDisplay _verticalPageDisplay;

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

        private int _contentSourceHorizontalLength;
        private int _contentSourceVerticalLength;

        private int PageDirectionContentLength => _navigation == Navigation.Horizontal ? _contentSourceHorizontalLength : _contentSourceVerticalLength;

        private Action<int, int, MenuButton> _bindItem;

        private PageDisplay _pageDisplay;

        private InputService input;

        public void SetButtonsContent(int horizontalSourceLength, int verticalSourceLength, Action<int, int, MenuButton> bindItem) {
            _contentSourceHorizontalLength = horizontalSourceLength;
            _contentSourceVerticalLength = verticalSourceLength;

            _bindItem = bindItem;

            BindButtonsContent(0);

            if (horizontalSourceLength > _buttons.Length && _navigation != Navigation.Horizontal) {
                throw new Exception("Horizontal source length was greater than buttons grid width when selected navigation mode wasn't horizontal.");
            }

            if (verticalSourceLength > _buttons[0].Length && _navigation != Navigation.Vertical) {
                throw new Exception("Vertical source length was greater than buttons grid height when selected navigation mode wasn't vertical.");
            }

            _pageDisplay = _navigation == Navigation.Horizontal
                ? _horizontalPageDisplay
                : _verticalPageDisplay;

            if (_pageDisplay != null) {
                if (PageDirectionContentLength > _buttons.Length) {
                    _pageDisplay.gameObject.SetActive(true);

                    _pageDisplay.SetDotsAmount(PageDirectionContentLength / _buttons.Length);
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

            (int x, int y) offset = _navigation == Navigation.Horizontal
                ? (page * _buttons.Length, 0)
                : (0, page * _buttons.Length);

            for (int x = 0; x < _buttons.Length; x++) {
                for (int y = 0; y < _buttons[0].Length; y++) {
                    if (x + offset.x < _contentSourceHorizontalLength && y + offset.y < _contentSourceVerticalLength) {
                        _buttons[x][y].gameObject.SetActive(true);
                        _bindItem.Invoke(x + offset.x, y + offset.y, _buttons[x][y]);
                    }
                    else {
                        _buttons[x][y].gameObject.SetActive(false);
                    }
                }
            }
        }



        private enum Navigation {
            Horizontal = 0,
            Vertical
        }

        [Flags]
        private enum Key {
            X = 1,
            C = 2
        }
    }
}
