using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform))]
    public class EncounterCharacterInfoDisplay : MonoBehaviour {
        private RectTransform _rectTransormBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransormBuffer);

        [SerializeField]
        private Image _icon;
        public Sprite Icon {
            get => _icon.sprite;
            set => _icon.sprite = value;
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

        public void Initialize(CharacterData data) {
            Icon = data.Character.EncounterIcon;
            MaxHealth = data.MaxHealth;
            Health = data.Health;
            Mana = data.Mana;
        }
    }
}
