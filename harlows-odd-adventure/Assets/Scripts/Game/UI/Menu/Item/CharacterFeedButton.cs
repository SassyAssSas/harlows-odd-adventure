using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Bluename {
    public class CharacterFeedButton : MenuButton {
        public override bool Selected { get; set; }

        [SerializeField]
        private Image _avatar;
        public Sprite Avatar {
            get => _avatar.sprite;
            set => _avatar.sprite = value;
        }

        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        public string Name {
            get => _nameDisplay.text;
            set => _nameDisplay.text = value;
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
            Avatar = data.Character.MenuAvatar;
            Name = data.Character.Name;
            MaxHealth = data.MaxHealth; // it is important to set max health before health
            Health = data.Health;
            Mana = data.Mana;
        }
    }
}
