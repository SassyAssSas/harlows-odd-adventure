using UnityEngine;
using Violoncello.Harlow.Global.UI;
using TMPro;

namespace Violoncello.Harlow.Gameplay {
    public class CharacterStatsDisplay : MonoBehaviour {
        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        private string _name;
        public string Name {
            get => _name;
            set {
                _name = value;

                _nameDisplay.text = $"\"{Name}\"";
            }
        }

        [Header("Regular Stats")]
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
        private TextMeshProUGUI _killsDisplay;
        private int _kills;
        public int Kills {
            get => _kills;
            set {
                _kills = value;
                _killsDisplay.text = value switch {
                    < 0 => "bro.",
                    >= 10000 and < 1000000 => FormatThousandsKills(value),
                    >= 1000000 => "MANY",
                    _ => value.ToString(),
                };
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

        [Header("Equipment")]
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

        [Header("Gold")]
        [SerializeField]
        private GameObject _goldStat;

        [SerializeField]
        private TextMeshProUGUI _goldValueDisplay;
        private int _gold;
        public int Gold {
            get => _gold;
            set {
                _gold = value;

                _goldValueDisplay.text = value.ToString();
            }
        }

        private const string NoneText = "(NONE)";
        private static readonly Color32 NoneColor = new Color32(128, 128, 128, 255);

        public void Initialize(CharacterModel data, int gold, int kills) {
            Name = data.Config.Name;
            Level = data.Level;

            Experience = data.Experience;
            NextExperience = data.NextExperience;

            MaxHealth = data.MaxHealth;
            Health = data.Health;

            Mana = data.Mana;

            Gold = gold;
            Kills = kills;

            _attackDisplay.SetMainAndAdditionValues(data.Attack, data.GetTotalEquipmentAttack());
            _defenseDisplay.SetMainAndAdditionValues(data.Defense, data.GetTotalEquipmentDefense());

            if (data.WeaponSlot.TryGetEquipment(out Equipment weapon)) {
                Weapon = weapon.Name;
                _weaponDisplay.color = Color.white;
            }
            else {
                Weapon = NoneText;
                _weaponDisplay.color = NoneColor;
            }

            if (data.ArmorSlot.TryGetEquipment(out Equipment armor)) {
                Armor = armor.Name;
                _armorDisplay.color = Color.white;
            }
            else {
                Armor = NoneText;
                _armorDisplay.color = NoneColor;
            }

            if (data.ShieldSlot.TryGetEquipment(out Equipment shield)) {
                Shield = shield.Name;
                _shieldDisplay.color = Color.white;
            }
            else {
                Shield = NoneText;
                _shieldDisplay.color = NoneColor;
            }

            if (data.BoostSlot.TryGetEquipment(out Equipment boost)) {
                Boost = boost.Name;
                _boostDisplay.color = Color.white;
            }
            else {
                Boost = NoneText;
                _boostDisplay.color = NoneColor;
            }
        }

        public void SetGoldStatVisible(bool value) {
            _goldStat.SetActive(value);
        }

        private string FormatThousandsKills(int value) {
            var str = value.ToString();
            str = str.Remove(str.Length - 3);
            str += 'k';

            return str;
        }
    }
}
