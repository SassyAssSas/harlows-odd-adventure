using System;
using System.Linq;
using Unity.VisualScripting.YamlDotNet.Core.Tokens;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [Serializable]
    public class CharacterModel {
        [field: Header("Static")]
        [field: SerializeField]
        public Character Config { get; private set; }

        public string Name => Config.Name;
        public Sprite MenuAvatar => Config.MenuAvatar;
        public Sprite Icon => Config.Icon;
        public SoulType Soul => Config.Soul;
        public Color AssociatedColor => Config.AssociatedColor;
        public Skill[] Skills => Config.Skills;

        [field: Header("Equipment")]
        [field: SerializeField]
        public Equipment Weapon { get; set; }

        [field: SerializeField]
        public Equipment Armor { get; set; }

        [field: SerializeField]
        public Equipment Shield { get; set; }

        [field: SerializeField]
        public BoostItem Boost { get; set; }

        [field: SerializeField]
        public int Experience { get; set; }

        public int MaxHealth => Level == 20 ? 99 : 16 + Level * 4;
        public int Attack => Mathf.FloorToInt((Level * 2 - 2) * Config.AttackMultiplier);
        public int Defense => Mathf.FloorToInt((Level - 1) / 4) * Config.DefenseMultiplier;

        public Equipment[] Equipment => new Equipment[4] { Weapon, Armor, Shield, Boost };

        public int Level { 
            get {
                for (int i = 0; i < LevelExperienceTable.Length - 1; i++) {
                    if (Experience >= LevelExperienceTable[i] && Experience < LevelExperienceTable[i + 1]) {
                        return i + 1;
                    }
                }

                return 20;
            }
            set {
                if (value < 1 || value > 20) {
                    Debug.LogError($"Level must be a value between 1 and 20 inclusively. You passed {value}. It will be clamped.");
                    value = Mathf.Clamp(value, 1, 20);
                }

                Experience = LevelExperienceTable[value - 1];
            }
        }
        public int NextExperience {
            get {
                for (int i = 0; i < LevelExperienceTable.Length - 1; i++) {
                    if (Experience >= LevelExperienceTable[i] && Experience < LevelExperienceTable[i + 1]) {
                        return LevelExperienceTable[i + 1] - Experience;
                    }
                }

                return 0;
            }
        }

        private static readonly int[] LevelExperienceTable = new int[20] {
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

        [field: SerializeField]
        public int Health { get; set; }

        [field: SerializeField]
        public int Mana { get; set; }

        public CharacterModel(Character character) {
            Config = character;
            Level = 1;
            Health = MaxHealth;
            Mana = 100;
        }

        public CharacterModel(Character character, int level) {
            Config = character;
            Level = level;
            Health = MaxHealth;
            Mana = 100;
        }

        public bool TryGetWeapon(out Equipment weapon) {
            weapon = Weapon;

            return weapon != null;
        }

        public bool TryGetArmor(out Equipment armor) {
            armor = Armor;

            return armor != null;
        }

        public bool TryGetShield(out Equipment shield) {
            shield = Shield;

            return shield != null;
        }

        public bool TryGetBoost(out BoostItem boost) {
            if (Boost != null && Boost is not BoostItem) { // ok
                Boost = null;
                Debug.LogWarning("Item in the boost slot isn't a boost.");
            }

            boost = Boost;

            return boost != null;
        }

        public void Heal(int value) {
            Health = Mathf.Clamp(Health + value, 0, MaxHealth);
        }

        public void Damage(int value) {
            Health = Mathf.Clamp(Health - value, 0, MaxHealth);
        }
        
        public void RestoreMana(int value) {
            Mana = Mathf.Clamp(Mana + value, 0, 100);
        }

        public void TakeMana(int value) {
            Mana = Mathf.Clamp(Mana - value, 0, 100);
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
                    Boost = replacement as BoostItem;
                    break;
                default:
                    throw new NotImplementedException($"Unhandled case: {slot}");
            }
        }
    }
}
