using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "GameData", menuName = "Project/GameData")]
    public class GameData : ScriptableObject {
        [Header("Characters")]
        private List<Character> characters;
        public IReadOnlyList<Character> Characters => characters;

        [Header("Items")]
        [SerializeField]
        private List<FoodItem> foodItems;
        public IReadOnlyList<FoodItem> FoodItems => foodItems;

        [SerializeField]
        private List<Equipment> equipment;
        public IReadOnlyList<Equipment> Equipment => equipment;

        [SerializeField]
        private List<KeyItem> keyItems;
        public IReadOnlyList<KeyItem> KeyItems => keyItems;

        public static GameData LoadFromResources() {
            return Resources.Load<GameData>("GameData.asset");
        }
    }
}
