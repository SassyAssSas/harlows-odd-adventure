using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "New Food Item", menuName = "Project/Items/Food")]
    public class FoodItem : Item {
        [field: SerializeField]
        public int RestoreMana { get; private set; }

        [field: SerializeField]
        public int RestoreHealth { get; private set; }
    }
}
