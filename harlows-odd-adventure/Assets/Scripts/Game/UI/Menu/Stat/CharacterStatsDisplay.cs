using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Bluename {
    [SerializeField]
    public class CharacterStatsDisplay : MonoBehaviour {
        [SerializeField]
        private Image _avatarDisplay;
        public Sprite Avatar {
            get => _avatarDisplay.sprite;
            set => _avatarDisplay.sprite = value;
        }

        [SerializeField]
        private TextMeshProUGUI _nameLevelDisplay;

        private string _name;
        public string Name {
            get => _name;
            set {
                _name = value;

                UpdateNameLevelDisplay();
            }
        }

        private int _level;
        public int Level {
            get => _level;
            set {
                _level = value;

                UpdateNameLevelDisplay();
            }
        }

        [SerializeField]
        private TextMeshProUGUI _expDisplay;

        private int _experience;
        public int Experience {
            get => _experience;
            set {
                _experience = value;

                _expDisplay.text = value.ToString();
            }
        }


        [SerializeField]
        private TextMeshProUGUI _nextDisplay;

        private int _nextExperience;
        public int NextExperience {
            get => _nextExperience;
            set {
                _nextExperience = value;

                _nextDisplay.text = value.ToString();
            }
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

        [SerializeField]
        private AdditionValueDisplay _attackDisplay;

        public int CharacterAttack {
            get => _attackDisplay.MainValue;
            set {
                _attackDisplay.MainValue = value;
            }
        }

        public int EquipmentAttack {
            get => _attackDisplay.AddictiveValue;
            set {
                _attackDisplay.AddictiveValue = value;
            }
        }

        [SerializeField]
        private AdditionValueDisplay _defenseDisplay;

        public int CharacterDefense {
            get => _defenseDisplay.MainValue;
            set {
                _defenseDisplay.MainValue = value;
            }
        }

        public int EquipmentDefense {
            get => _defenseDisplay.AddictiveValue;
            set {
                _defenseDisplay.AddictiveValue = value;
            }
        }

        public void Initialize(CharacterModel data) {
            Avatar = data.Character.MenuAvatar;
            Name = data.Character.Name;
            Level = data.Level;
            Experience = data.Experience;
            NextExperience = -1;

            MaxHealth = data.MaxHealth;
            Health = data.Health;

            Mana = data.Mana;

            _attackDisplay.SetMainAndAdditionValues(data.Attack, data.GetTotalEquipmentAttack());
            _defenseDisplay.SetMainAndAdditionValues(data.Defense, data.GetTotalEquipmentDefense());
        }

        private void UpdateNameLevelDisplay() {
            _nameLevelDisplay.text = $"{_name} - LV {_level}";
        }
    }
}
