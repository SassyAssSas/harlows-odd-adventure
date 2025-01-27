using System;
using UnityEngine;

namespace Violoncello.Bluename {
    [Serializable]
    public class CharacterData {
        [field: Header("Static")]
        [field: SerializeField]
        public Character Character { get; private set; }

        [field: Header("Equipment")]
        [field: SerializeField]
        public Equipment Weapon { get; set; }

        [field: SerializeField]
        public Equipment Armor { get; set; }

        [field: SerializeField]
        public Equipment Shield { get; set; }

        [field: SerializeField]
        public Equipment Boost { get; set; }

        [Header("Values")]
        [SerializeField]
        private int _level;
        public int Level {
            get => _level;
            set {
                if (value < 1 || value > 20) {
                    Debug.LogWarning("Level must be in a range between 1 and 20 inclusively.");

                    value = Mathf.Clamp(value, 1, 20);
                }

                _level = value;

                MaxHealth = _level == 20
                    ? 99
                    : 16 + _level * 4;
            }
        }

        [SerializeField]
        private int _mana;
        public int Mana {
            get => _mana;
            set {
                if (value < 0 || value > 100) {
                    Debug.LogWarning("Level must be in a range between 0 and 100 inclusively.");

                    value = Mathf.Clamp(value, 0, 100);
                }

                _mana = value;
            }
        }

        public int Health { get; private set; }
        public int MaxHealth { get; private set; }
        public int Experience { get; private set; }
    }
}
