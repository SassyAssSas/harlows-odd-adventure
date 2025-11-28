using UnityEngine;
using UnityEngine.UI;
using Violoncello.Harlow.Global.UI;
using TMPro;

namespace Violoncello.Harlow.Gameplay {
    [SerializeField]
    public class CharacterStatsDisplay : MonoBehaviour {
        [SerializeField]
        private Image _avatarDisplay;
        public Sprite Avatar {
            get => _avatarDisplay.sprite;
            set => _avatarDisplay.sprite = value;
        }

        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        public string Name {
            get => _nameDisplay.text;
            set => _nameDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _levelDisplay;
        private int _level;
        public int Level {
            get => _level;
            set {
                _level = value;

                _levelDisplay.text = value.ToString();
            }
        }

        [SerializeField]
        private TextMeshProUGUI _expDisplay;

        private int _experience;
        public int Experience {
            get => _experience;
            set {
                _experience = value;

                _expDisplay.text = value >= Constants.MaxExperience
                    ? "(MAX!)"
                    : value.ToString();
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

        public int Health {
            get => _healthValueDisplay.Value;
            set => _healthValueDisplay.Value = value;
        }

        public int MaxHealth {
            get => _healthValueDisplay.MaxValue;
            set => _healthValueDisplay.MaxValue = value;
        }

        [SerializeField]
        private PercentageValueDisplay _manaValueDisplay;

        public int Mana {
            get => _healthValueDisplay.Value;
            set => _manaValueDisplay.Value = value;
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

        [SerializeField]
        private TextMeshProUGUI _weaponDisplay;
        public string Weapon {
            get => _weaponDisplay.text;
            set => _weaponDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _armorDisplay;
        public string Armor {
            get => _armorDisplay.text;
            set => _armorDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _shieldDisplay;
        public string Shield {
            get => _shieldDisplay.text;
            set => _shieldDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _boostDisplay;
        public string Boost {
            get => _boostDisplay.text;
            set => _boostDisplay.text = value;
        }

        public void Initialize(CharacterModel data) {
            Avatar = data.Config.MenuAvatar;
            Name = data.Config.Name;
            Level = data.Level;

            Experience = data.Experience;
            NextExperience = data.NextExperience;

            MaxHealth = data.MaxHealth;
            Health = data.Health;

            Mana = data.Mana;
            
            _attackDisplay.SetMainAndAdditionValues(data.Attack, data.GetTotalEquipmentAttack());
            _defenseDisplay.SetMainAndAdditionValues(data.Defense, data.GetTotalEquipmentDefense());

            const string ItemMissingText = "(none)";

            Weapon = data.WeaponSlot.TryGetEquipment(out Equipment weapon)
                ? weapon.Name
                : ItemMissingText;

            Armor = data.ArmorSlot.TryGetEquipment(out Equipment armor)
                ? armor.Name
                : ItemMissingText;

            Shield = data.ShieldSlot.TryGetEquipment(out Equipment shield)
                ? shield.Name
                : ItemMissingText;

            Boost = data.BoostSlot.TryGetEquipment(out BoostItem boost)
                ? boost.Name
                : ItemMissingText;
        }
    }
}
