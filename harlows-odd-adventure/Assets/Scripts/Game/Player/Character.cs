using UnityEngine;

namespace Violoncello.Bluename {
    public class Character {
        private string _name;
        public string Name {
            get => _name;
            set {
                if (value.Length > 6) {
                    Debug.LogWarning("Character name can't be longer than 6 characters.");

                    value = value[0..6];
                }

                _name = value;
            } 
        }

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

        public Equipment Weapon { get; set; }
        public Equipment Armor { get; set; }
        public Equipment Shield { get; set; }
        public Equipment Boost { get; set; }
    }
}
