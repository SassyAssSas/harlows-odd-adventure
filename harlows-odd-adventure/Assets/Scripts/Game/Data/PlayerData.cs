using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

namespace Violoncello.Bluename {
    public class PlayerData : MonoBehaviour {
        [SerializeField]
        private int _gold;
        public int Gold {
            get => _gold;
            set => Mathf.Clamp(value, 0, 999999);
        }

        [SerializeField]
        private Room _currentRoom;
        public Room CurrentRoom {
            get => _currentRoom;
            set => _currentRoom = value;
        }

        [SerializeField] 
        private List<ItemAmountPair<FoodItem>> foodItems;
        public IReadOnlyList<ItemAmountPair<FoodItem>> FoodItems => foodItems;

        [SerializeField]
        private List<ItemAmountPair<Equipment>> equipment;
        public IReadOnlyList<ItemAmountPair<Equipment>> Equipment => equipment;

        [SerializeField]
        private List<ItemAmountPair<KeyItem>> keyItems;
        public IReadOnlyList<ItemAmountPair<KeyItem>> KeyItems => keyItems;

        [SerializeField]
        private CharacterData[] partyMembers = new CharacterData[3];
        public IReadOnlyList<CharacterData> PartyMembers => partyMembers;

        public void AddFoodItem(FoodItem item) {
            // Will cause a bug if there are 2 different items with the same name
            // But I just won't create items like that
            var pair = foodItems.FirstOrDefault(p => p.Item.Name == item.Name);

            if (pair != null) {
                pair.Amount++;
            }
            else {
                foodItems.Add(new(item, 1));
            }
        }

        public void RemoveFoodItem(FoodItem item) {
            foodItems.RemoveAll(p => p.Item == item);
        }

        public void AddEquipmentItem(Equipment item) {
            var pair = equipment.FirstOrDefault(p => p.Item.Name == item.Name);

            if (pair != null) {
                pair.Amount++;
            }
            else {
                equipment.Add(new(item, 1));
            }
        }

        public void RemoveEquipmentItem(Equipment item) {
            equipment.RemoveAll(p => p.Item == item);
        }

        public void AddKeyItem(KeyItem item) {
            var pair = keyItems.FirstOrDefault(p => p.Item.Name == item.Name);

            if (pair != null) {
                pair.Amount++;
            }
            else {
                keyItems.Add(new(item, 1));
            }
        }

        [Serializable]
        public class ItemAmountPair<T> where T : Item {
            [field: SerializeField]
            public T Item { get; set; }

            [field: SerializeField, Min(1)]
            public int Amount { get; set; }

            public ItemAmountPair(T item, int amount) {
                Item = item;
                Amount = amount;
            }
        }
    }
}
