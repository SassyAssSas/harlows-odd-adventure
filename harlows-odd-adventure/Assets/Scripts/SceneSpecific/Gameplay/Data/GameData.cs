using System;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "GameData", menuName = "Project/GameData")]
    public class GameData : ScriptableObject {
        [Header("Characters")]
        [SerializeField]
        private List<Character> _characters;
        public IReadOnlyList<Character> Characters => _characters;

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

        public void OnValidate() {
            for (int i = 0; i < _characters.Count; i++) {
                if (_characters[i] != null) {
                    _characters[i].Id = i;
                }
            }

            for (int i = 0; i < _foodItems.Count; i++) {
                if (_foodItems[i] != null) {
                    _foodItems[i].Id = i;
                }
            }

            for (int i = 0; i < equipment.Count; i++) {
                if (equipment[i] != null) {
                    equipment[i].Id = i;
                }
            }

            for (int i = 0; i < _keyItems.Count; i++) {
                if (_keyItems[i] != null) {
                    _keyItems[i].Id = i;
                }
            }

            for (int i = 0; i < _rooms.Count; i++) {
                if (_rooms[i] != null) {
                    _rooms[i].Id = i;
                }
            }
        }

        public static GameData LoadFromResources() {
            return Resources.Load<GameData>("GameData.asset");
        }

        public abstract class IdentifiableScriptableObject : ScriptableObject, IEquatable<IdentifiableScriptableObject> {
            [field: SerializeField, InspectorReadOnly]
            public int Id { get; set; }

            public bool Equals(IdentifiableScriptableObject other) {
                return this == other;
            }
        }
    }
}
