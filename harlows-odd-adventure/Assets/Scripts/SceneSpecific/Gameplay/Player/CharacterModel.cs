using System;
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
        public EquipmentSlot WeaponSlot { get; private set; }

        [field: SerializeField]
        public EquipmentSlot ArmorSlot { get; private set; }

        [field: SerializeField]
        public EquipmentSlot ShieldSlot { get; private set; }

        [field: SerializeField]
        public EquipmentSlot BoostSlot { get; private set; }

        [field: SerializeField]
        private int _experience;
        public int Experience {
            get => _experience;
            set => _experience = Mathf.Clamp(value, 0, 99999); 
        }

        public int MaxHealth => Level == 20 ? 99 : 16 + Level * 4;
        public int Attack => Mathf.FloorToInt((Level * 2 - 2) * Config.AttackMultiplier);
        public int Defense => Mathf.FloorToInt((Level - 1) / 4) * Config.DefenseMultiplier;

        public bool HasFullHealth => Health == MaxHealth;
        public bool HasFullMana => Mana == 100;

        public EquipmentSlot[] EquipmentSlots => new EquipmentSlot[4] { WeaponSlot, ArmorSlot, ShieldSlot, BoostSlot };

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

            WeaponSlot = new EquipmentSlot(EquipmentType.Weapon);
            ArmorSlot = new EquipmentSlot(EquipmentType.Armor);
            ShieldSlot = new EquipmentSlot(EquipmentType.Shield);
            BoostSlot = new EquipmentSlot(EquipmentType.Boost);
        }

        public CharacterModel(Character character, int level) {
            Config = character;
            Level = level;
            Health = MaxHealth;
            Mana = 100;

            WeaponSlot = new EquipmentSlot(EquipmentType.Weapon);
            ArmorSlot = new EquipmentSlot(EquipmentType.Armor);
            ShieldSlot = new EquipmentSlot(EquipmentType.Shield);
            BoostSlot = new EquipmentSlot(EquipmentType.Boost);
        }

        public void Heal(int value) {
            Health = Mathf.Clamp(Health + value, 0, MaxHealth);
        }

        public void Damage(int value) {
            Health = Mathf.Clamp(Health - value, 0, MaxHealth);
        }

        /// <summary>
        /// Damages the character but leaves them at least 1 HP
        /// </summary>
        /// <param name="value">Damage value</param>
        public void SafeDamage(int value) {
            Health = Mathf.Clamp(Health - value, 1, MaxHealth);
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

            foreach (var slot in EquipmentSlots) {
                if (slot.TryGetEquipment(out Equipment equipment)) {
                    value += equipment.Attack;
                }
            }

            return value;
        }

        public int GetTotalEquipmentDefense() {
            var value = 0;

            foreach (var slot in EquipmentSlots) {
                if (slot.TryGetEquipment(out Equipment equipment)) {
                    value += equipment.Defense;
                }
            }

            return value;
        }

        public bool HasEquipmentOfType(EquipmentType slot) {
            return slot switch {
                EquipmentType.Weapon => WeaponSlot.ContainsItem(),
                EquipmentType.Armor => ArmorSlot.ContainsItem(),
                EquipmentType.Shield => ShieldSlot.ContainsItem(),
                EquipmentType.Boost => BoostSlot.ContainsItem(),
                _ => throw new NotImplementedException($"Unhandled case: {slot}"),
            };
        }

        public bool TryGetEquipmentByType(EquipmentType slot, out Equipment equipment) {
            return slot switch {
                EquipmentType.Weapon => WeaponSlot.TryGetEquipment(out equipment),
                EquipmentType.Armor => ArmorSlot.TryGetEquipment(out equipment),
                EquipmentType.Shield => ShieldSlot.TryGetEquipment(out equipment),
                EquipmentType.Boost => BoostSlot.TryGetEquipment(out equipment),
                _ => throw new NotImplementedException($"Unhandled case: {slot}"),
            };
        }

        public bool TrySetEquipmentByType(EquipmentType slot, Equipment replacement) {
            return slot switch {
                EquipmentType.Weapon => WeaponSlot.TrySetEquipment(replacement),
                EquipmentType.Armor => ArmorSlot.TrySetEquipment(replacement),
                EquipmentType.Shield => ShieldSlot.TrySetEquipment(replacement),
                EquipmentType.Boost => BoostSlot.TrySetEquipment(replacement),
                _ => throw new NotImplementedException($"Unhandled case: {slot}"),
            };
        }

        public void RemoveEquipmentOfType(EquipmentType slot) {
            switch (slot) {
                case EquipmentType.Weapon:
                    WeaponSlot.Clear();
                    break;
                case EquipmentType.Armor:
                    ArmorSlot.Clear();
                    break;
                case EquipmentType.Shield:
                    ShieldSlot.Clear();
                    break;
                case EquipmentType.Boost:
                    BoostSlot.Clear();
                    break;
                default:
                    throw new NotImplementedException($"Unhandled case: {slot}");
            }
        }

        public void SetEquipmentInFittingSlot(Equipment equipment) {
            switch (equipment.Type) {
                case EquipmentType.Weapon:
                    WeaponSlot.TrySetEquipment(equipment);
                    break;
                case EquipmentType.Armor:
                    ArmorSlot.TrySetEquipment(equipment);
                    break;
                case EquipmentType.Shield:
                    ShieldSlot.TrySetEquipment(equipment);
                    break;
                case EquipmentType.Boost:
                    BoostSlot.TrySetEquipment(equipment);
                    break;
                default:
                    throw new NotImplementedException($"Unhandled case: {equipment.Type}");
            }
        }
    }
}
