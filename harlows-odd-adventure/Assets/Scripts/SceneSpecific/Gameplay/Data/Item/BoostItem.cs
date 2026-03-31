using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Boost Item", menuName = "Project/Items/Boost")]
    public class BoostItem : Equipment {
        [field: Header("Boost Item")]
        [field: Header("General Boosts")]
        [field: SerializeField]
        public int StartTensionPointsAddition { get; private set; }

        [field: SerializeField]
        public bool EnableGuaranteedFleeAbility { get; private set; }

        [field: Header("Restore Stats per Turn")]
        [field: SerializeField]
        public int GiveManaPercentageEachTurn { get; private set; }

        [field: Header("Soul")]
        [field: SerializeField]
        public int ExtraInvincibilityFrames { get; private set; }

        [field: SerializeField]
        public bool IncreaseGrazeArea { get; private set; }
        
        [field: SerializeField]
        public bool EnableDashAbility { get; private set; }
    }
}
