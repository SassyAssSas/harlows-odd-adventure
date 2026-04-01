using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class AsrielPartyInteraction : PartyMemberInteraction {
        [SerializeField]
        private KeyItem _requiredItem;

        [SerializeField]
        private Equipment _presetShield;

        [Header("Debug")]
        [SerializeField]
        private bool _forceConditionFulfilled;

        protected override bool IsConditionFulfilled() {
            return SessionModel.KeyItems.Any(p => p.Item == _requiredItem) || _forceConditionFulfilled;
        }

        protected override void OnCharacterRecruited(CharacterModel characterModel) {
            SessionModel.KeyItems.Remove(_requiredItem, 1);
            characterModel.SetEquipmentInFittingSlot(_presetShield);
        }
    }
}
