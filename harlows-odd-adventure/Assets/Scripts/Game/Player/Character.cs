using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

namespace Violoncello.Bluename {
    public class Character {
        public string Name { get; private set; }
        public int Level { get; private set; }

        public int MaxHealth { get; private set; }
        public int Health { get; private set; }

        public int Experience { get; private set; }

        public void SetName(string value) {
            if (Name.Length > 6) {
                Debug.LogWarning("Character name can't be longer than 6 characters.");

                value = value[0..6];
            }

            Name = value;
        }

        public void SetLevel(int value) {
            if (value < 1 || value > 20) {
                Debug.LogWarning("Level must be in a range between 1 and 20 inclusively.");

                value = Mathf.Clamp(value, 1, 20);
            }

            Level = value;

            MaxHealth = Level == 20
                ? 99
                : 16 + Level * 4;
        }


    }
}
