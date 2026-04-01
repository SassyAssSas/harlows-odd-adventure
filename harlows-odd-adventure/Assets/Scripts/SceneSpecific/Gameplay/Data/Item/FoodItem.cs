using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Food Item", menuName = "Project/Items/Food")]
    public class FoodItem : Item {
        [field: Header("Encounter Description")]
        [field: SerializeField]
        public string EncounterDescription { get; private set; }

        [field: SerializeField]
        public bool OverrideEncounterDescription { get; private set; }

        [field: Header("Alive")]
        [field: SerializeField]
        public int RestoreMana { get; private set; }

        [field: SerializeField]
        public bool RestoreManaInPercents { get; private set; }

        [field: SerializeField]
        public int RestoreHealth { get; private set; }

        [field: SerializeField]
        public bool RestoreHealthInPercents { get; private set; }

        [field: Header("Fallen")]
        [field: SerializeField]
        public int RestoreHealthForFallen { get; private set; }

        [field: SerializeField]
        public bool RestoreHealthForFallenInPercents { get; private set; }

        [field: SerializeField]
        public bool CanBeUsedOnFallen { get; private set; }

        [field: Header("Special")]
        [field: SerializeField]
        public bool ClearsStatusEffects { get; private set; }

        private void OnValidate() {
            if (RestoreHealthInPercents) {
                RestoreHealth = Mathf.Clamp(RestoreHealth, 0, 100);
            }

            if (RestoreManaInPercents) {
                RestoreMana = Mathf.Clamp(RestoreMana, 0, 100);
            }

            if (RestoreHealthForFallenInPercents) {
                RestoreHealthForFallen = Mathf.Clamp(RestoreHealthForFallen, 0, 100);
            }
        }
    }
}
