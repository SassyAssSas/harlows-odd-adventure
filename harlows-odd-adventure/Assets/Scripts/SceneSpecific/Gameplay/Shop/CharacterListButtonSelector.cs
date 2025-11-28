using System;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay {
    public class CharacterListButtonSelector : ListButtonSelector {
        [SerializeField]
        private RectTransform _buttonsContainer;

        [SerializeField]
        private Vector2 _centerPosition;

        [SerializeField]
        private int _spacing;

        [SerializeField]
        private int _buttonsContainerPadding;

        private RawImage _selectionMarkerImage;

        private int ButtonsAmount = 3;

        protected override void Awake() {
            base.Awake();
            
            _selectionMarker.TryGetComponent(out _selectionMarkerImage);
        }

        public override void SetButtonsContent(int sourceLength, Action<int, MenuButton> bindItem, Func<int, CustomSound> customSounds = null) {
            base.SetButtonsContent(sourceLength, bindItem, customSounds);

            var edgePosition = _navigation == Navigation.Horizontal
                ? _centerPosition.But(x: _centerPosition.x - (_spacing * (sourceLength - 1) / 2)) 
                : _centerPosition.But(y: _centerPosition.y + (_spacing * (sourceLength - 1) / 2));

            var step = _navigation == Navigation.Horizontal
                ? _spacing * Vector2.right 
                : _spacing * Vector2.down;

            for (int i = 0; i < _buttons.Length; i++) {
                _buttons[i].RectTransform.anchoredPosition = edgePosition + step * i;
            }

            _buttonsContainer.sizeDelta = _navigation == Navigation.Horizontal
                ? _buttonsContainer.sizeDelta.But(x: _spacing * (sourceLength - 1) + _buttons[0].RectTransform.sizeDelta.x * 2 + _buttonsContainerPadding * 2)
                : _buttonsContainer.sizeDelta.But(y: _spacing * (sourceLength - 1) + _buttons[0].RectTransform.sizeDelta.y * 2 + _buttonsContainerPadding * 2);
        }

        public bool TryGetSelectionMarkerImage(out RawImage image) {
            image = _selectionMarkerImage;
            return image != null;
        }

        private void OnValidate() {
            _buttons ??= new MenuButton[ButtonsAmount];

            if (_buttons.Length != ButtonsAmount) {
                Array.Resize(ref _buttons, ButtonsAmount);
            }
            
            for (int i = 0; i < _buttons.Length; i++) {
                if (_buttons[i] is not ImageButton and not null) {
                    _buttons[i] = null;
                    Debug.LogWarning($"{nameof(CharacterListButtonSelector)} only accepts {nameof(ImageButton)} buttons.");
                }
            }
        }
    }
}
