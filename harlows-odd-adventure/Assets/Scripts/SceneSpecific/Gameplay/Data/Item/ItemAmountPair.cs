using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [Serializable]
    public class ItemAmountPair<T> : IReadOnlyItemAmountPair<T> {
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
