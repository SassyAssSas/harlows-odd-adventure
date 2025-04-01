using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Food Item", menuName = "Project/Items/Food")]
    public class FoodItem : Item {
        [field: SerializeField]
        public int RestoreMana { get; private set; }

        [field: SerializeField]
        public bool RestoreManaInPercents { get; private set; }

        [field: SerializeField]
        public int RestoreHealth { get; private set; }

        [field: SerializeField]
        public bool RestoreHealthInPercents { get; private set; }

        [field: SerializeField]
        public bool CanBeUsedOnDead { get; private set; }

        [field: SerializeField]
        public bool ClearsStatusEffects { get; private set; }

        private void OnValidate() {
            if (RestoreHealthInPercents) {
                RestoreHealth = Mathf.Clamp(RestoreHealth, 0, 100);
            }

            if (RestoreManaInPercents) {
                RestoreMana = Mathf.Clamp(RestoreMana, 0, 100);
            }
        }
    }
}
