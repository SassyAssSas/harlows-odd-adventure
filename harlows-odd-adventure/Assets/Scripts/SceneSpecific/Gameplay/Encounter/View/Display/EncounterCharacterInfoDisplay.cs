using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform))]
    public class EncounterCharacterInfoDisplay : MonoBehaviour {
        private RectTransform _rectTransormBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransormBuffer);

        [SerializeField]
        private Vector2 _positionForFullSize;

        [SerializeField]
        private Vector2 _positionForHalfSize;

        [SerializeField]
        private Vector2 _positionForThirdSize;

        [SerializeField]
        private Image _icon;
        public Sprite Icon {
            get => _icon.sprite;
            set => _icon.sprite = value;
        }

        private Color IconColor {
            get => _icon.color;
            set => _icon.color = value;
        }

        [SerializeField]
        private SlashValueDisplay _healthValueDisplay;

        [SerializeField]
        private BarDisplay _healthBar;

        public int Health {
            get => _healthValueDisplay.Value;
            set {
                _healthValueDisplay.Value = value;
                _healthBar.FillingPercentage = (float)_healthValueDisplay.Value / _healthValueDisplay.MaxValue;
            }
        }

        public int MaxHealth {
            get => _healthValueDisplay.MaxValue;
            set {
                _healthValueDisplay.MaxValue = value;
                _healthBar.FillingPercentage = (float)_healthValueDisplay.Value / _healthValueDisplay.MaxValue;
            }
        }

        [SerializeField]
        private PercentageValueDisplay _manaValueDisplay;

        [SerializeField]
        private BarDisplay _manaBar;

        public int Mana {
            get => _healthValueDisplay.Value;
            set {
                _manaValueDisplay.Value = value;
                _manaBar.FillingPercentage = (float)value / 100;
            }
        }

        private CharacterInfoDisplaySize _size;
        public CharacterInfoDisplaySize Size {
            get => _size;
            set {
                _size = value;

                RectTransform.sizeDelta = CharacterInfoDisplaySizeToVector2(value);
                RectTransform.anchoredPosition = GetPositionForSize(value);

                _healthBar.UpdateFilling();
                _manaBar.UpdateFilling();
            }
        }

        public void Initialize(CharacterModel data, CharacterInfoDisplaySize size) {
            Icon = data.Icon;
            IconColor = data.AssociatedColor;
            MaxHealth = data.MaxHealth;
            Health = data.Health;
            Mana = data.Mana;

            Size = size;
        }

        private Vector2 CharacterInfoDisplaySizeToVector2(CharacterInfoDisplaySize size) {
            return size switch {
                CharacterInfoDisplaySize.Full => new Vector2(180f, 31f),
                CharacterInfoDisplaySize.Half => new Vector2(180f, 31f),
                CharacterInfoDisplaySize.Third => new Vector2(138f, 31f),
                _ => throw new System.NotImplementedException($"Unhandled size: {size}"),
            };
        }

        private Vector2 GetPositionForSize(CharacterInfoDisplaySize size) {
            return size switch {
                CharacterInfoDisplaySize.Full => _positionForFullSize,
                CharacterInfoDisplaySize.Half => _positionForHalfSize,
                CharacterInfoDisplaySize.Third => _positionForThirdSize,
                _ => throw new System.NotImplementedException($"Unhandled size: {size}"),
            };
        }
    }
}
