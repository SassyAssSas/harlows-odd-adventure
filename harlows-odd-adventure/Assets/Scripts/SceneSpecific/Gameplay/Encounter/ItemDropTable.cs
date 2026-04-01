using System;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [Serializable]
    public class ItemDropTable {
        [field: SerializeField, Range(0f, 1f)]
        public float DropChance { get; private set; }

        [SerializeField]
        private Item[] _items = Array.Empty<Item>();
        public IReadOnlyCollection<Item> Items => _items;

        public bool TryGetDrop(out Item item) {
            if (_items.Length == 0 || UnityEngine.Random.value > DropChance) {
                item = null;
                return false;
            }

            item = _items[UnityEngine.Random.Range(0, _items.Length)];
            return true;
        }
    }
}
