using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Boost Item", menuName = "Project/Items/Boost")]
    public class BoostItem : Equipment {
        [field: Header("Boosts")]
        [field: SerializeField]
        public int StartTensionPointsAddition { get; private set; }

        [field: SerializeField]
        public bool IncreaseGrazeArea { get; private set; }

        [field: SerializeField]
        public int ExtraInvincibilityFrames { get; private set; }

        [field: SerializeField]
        public int ExtraManaEachTurn { get; private set; }

        [field: SerializeField]
        public int HealHealthPercentageEachTurn { get; private set; }
    }
}
