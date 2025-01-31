using System;
using System.Linq;
using UnityEngine;

namespace Violoncello.Bluename {
    [Serializable]
    public class CharacterData {
        [field: Header("Static")]
        [field: SerializeField]
        public Character Character { get; private set; }

        public string Name => Character.Name;
        public Sprite MenuAvatar => Character.MenuAvatar;
        public Sprite Icon => Character.EncounterIcon;
        public SoulType Soul => Character.Soul;
        public Color AssociatedColor => Character.AssociatedColor;

        [field: Header("Equipment")]
        [field: SerializeField]
        public Equipment Weapon { get; set; }

        [field: SerializeField]
        public Equipment Armor { get; set; }

        [field: SerializeField]
        public Equipment Shield { get; set; }

        [field: SerializeField]
        public Equipment Boost { get; set; }

        [field: SerializeField]
        public int Experience { get; set; }

        public int MaxHealth => _level == 20 ? 99 : 16 + _level * 4;
        public int Attack => _level * 2 - 2;
        public int Defense => _level / 4;
        public Equipment[] Equipment => new Equipment[4] { Weapon, Armor, Shield, Boost };

        [SerializeField]
        private int _level;
        public int Level {
            get => _level;
            set {
                _level = Mathf.Clamp(value, 1, 20);
            }
        }

        [SerializeField]
        private int _health;
        public int Health {
            get => _health;
            set {
                _health = Mathf.Clamp(value, 0, MaxHealth);
            }
        }

        [SerializeField]
        private int _mana;
        public int Mana {
            get => _mana;
            set {
                _mana = Mathf.Clamp(value, 0, 100);
            }
        }

        public int GetTotalEquipmentAttack() {
            var value = 0;

            foreach (var piece in Equipment) {
                if (piece != null) {
                    value += piece.Attack;
                }
            }

            return value;
        }

        public int GetTotalEquipmentDefense() {
            var value = 0;

            foreach (var piece in Equipment) {
                if (piece != null) {
                    value += piece.Defense;
                }
            }

            return value;
        }

        public void ReplaceEquipmentInSlot(EquipmentSlot slot, Equipment replacement) {
            switch (slot) {
                case EquipmentSlot.Weapon:
                    Weapon = replacement;
                    break;
                case EquipmentSlot.Armor:
                    Armor = replacement;
                    break;
                case EquipmentSlot.Shield:
                    Shield = replacement;
                    break;
                case EquipmentSlot.Boost:
                    Boost = replacement;
                    break;
            }
        }
    }
}
