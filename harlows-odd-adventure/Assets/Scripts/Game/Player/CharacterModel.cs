using System;
using System.Linq;
using UnityEngine;

namespace Violoncello.Bluename {
    [Serializable]
    public class CharacterModel {
        [field: Header("Static")]
        [field: SerializeField]
        public Character Character { get; private set; }

        public string Name => Character.Name;
        public Sprite MenuAvatar => Character.MenuAvatar;
        public Sprite Icon => Character.Icon;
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

        public int MaxHealth => Level == 20 ? 99 : 16 + Level * 4;
        public int Attack => Level * 2 - 2;
        public int Defense => Level / 4;
        public Equipment[] Equipment => new Equipment[4] { Weapon, Armor, Shield, Boost };
        public int Level { 
            get {
                for (int i = 0; i < LevelExperienceChart.Length - 1; i++) {
                    if (Experience >= LevelExperienceChart[i] && Experience < LevelExperienceChart[i + 1]) {
                        return i + 1;
                    }
                }

                return 20;
            }
        }
        public int NextExperience {
            get {
                for (int i = 0; i < LevelExperienceChart.Length - 1; i++) {
                    if (Experience >= LevelExperienceChart[i]) {
                        return LevelExperienceChart[i + 1] - Experience;
                    }
                }

                return -1;
            }
        }

        private static readonly int[] LevelExperienceChart = new int[20] {
            0,      // 1
            10,     // 2
            30,     // 3 
            70,     // 4 
            120,    // 5
            200,    // 6
            300,    // 7
            500,    // 8
            800,    // 9
            1200,   // 10
            1700,   // 11
            2500,   // 12
            3500,   // 13
            5000,   // 14
            7000,   // 15
            10000,  // 16
            15000,  // 17
            25000,  // 18
            50000,  // 19
            99999   // 20
        };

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

        public CharacterModel(Character character) {
            Character = character;
        }

        public int GetTotalAttack() {
            return GetTotalEquipmentAttack() + Attack;
        }

        public int GetTotalDefense() {
            return GetTotalEquipmentDefense() + Defense;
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
