using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class CharaPartyInteraction : PartyMemberInteraction {
        [SerializeField]
        private KeyItem _toyKnifeKeyItem;

        [SerializeField]
        private Equipment _toyKnife;

        [Header("Debug")]
        [SerializeField]
        private bool _forceConditionFulfilled;

        protected override bool IsConditionFulfilled() {
            return SessionModel.KeyItems.Any(p => p.Item == _toyKnifeKeyItem) || _forceConditionFulfilled;
        }

        protected override void OnCharacterRecruited(CharacterModel characterModel) {
            characterModel.SetEquipmentInFittingSlot(_toyKnife);
            SessionModel.KeyItems.Remove(_toyKnifeKeyItem, 1);
        }
    }
}
