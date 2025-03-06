using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public interface IItemList {
        public int Count { get; }
        public void RemoveAt(int id, int amount);
    }
}
