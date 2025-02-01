using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "GameData", menuName = "Project/GameData")]
    public class GameData : ScriptableObject {
        [Header("Characters")]
        [SerializeField]
        private List<Character> characters;
        public IReadOnlyList<Character> Characters => characters;

        [Header("Items")]
        [SerializeField]
        private List<FoodItem> _foodItems;
        public IReadOnlyList<FoodItem> FoodItems => _foodItems;

        [SerializeField]
        private List<Equipment> equipment;
        public IReadOnlyList<Equipment> Equipment => equipment;

        [SerializeField]
        private List<KeyItem> _keyItems;
        public IReadOnlyList<KeyItem> KeyItems => _keyItems;

        [Header("Rooms")]
        [SerializeField]
        private List<Room> _rooms;
        public IReadOnlyList<Room> Rooms => _rooms;

        public static GameData LoadFromResources() {
            return Resources.Load<GameData>("GameData.asset");
        }
    }
}
