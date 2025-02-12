using UnityEngine;
using System.Collections.Generic;
using System;
using System.Linq;

namespace Violoncello.Bluename {
    public class SessionModel : MonoBehaviour {
        [SerializeField]
        private int _gold;
        public int Gold {
            get => _gold;
            set => Mathf.Clamp(_gold + value, 0, 999999);
        }

        [SerializeField]
        private Room _currentRoom;
        public Room CurrentRoom {
            get => _currentRoom;
            set => _currentRoom = value;
        }

        [SerializeField] 
        private List<ItemAmountPair<FoodItem>> foodItems = new();
        public IReadOnlyList<ItemAmountPair<FoodItem>> FoodItems => foodItems;

        [SerializeField]
        private List<ItemAmountPair<Equipment>> equipment = new();
        public IReadOnlyList<ItemAmountPair<Equipment>> Equipment => equipment;

        [SerializeField]
        private List<ItemAmountPair<KeyItem>> keyItems = new();
        public IReadOnlyList<ItemAmountPair<KeyItem>> KeyItems => keyItems;

        [SerializeField]
        private List<CharacterModel> partyMembers = new();
        public IReadOnlyList<CharacterModel> PartyMembers => partyMembers;

        public DateTime SessionStartDateTime { get; set; }

        public int PreSessionPlaytimeMinutes { get; set; }
        public int PreSessionPlaytimeSeconds { get; set; }

        public void Reset() {
            Gold = 0;
            CurrentRoom = null;
            foodItems.Clear();
            equipment.Clear();
            keyItems.Clear();
            partyMembers.Clear();
            SessionStartDateTime = default;
            PreSessionPlaytimeMinutes = 0;
            PreSessionPlaytimeSeconds = 0;
        }

        public void AddPartyMember(CharacterModel characterModel) {
            partyMembers.Add(characterModel);
        }

        public void AddFoodItem(FoodItem item) {
            var pair = foodItems.FirstOrDefault(p => p.Item.Id == item.Id);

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
            var pair = equipment.FirstOrDefault(p => p.Item.Id == item.Id);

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
            var pair = keyItems.FirstOrDefault(p => p.Item.Id == item.Id);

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

            public ItemAmountPair(ItemAmountPair<T> obj) {
                Item = obj.Item;
                Amount = obj.Amount;
            }
        }
    }
}
