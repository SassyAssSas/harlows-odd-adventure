namespace Violoncello.Harlow.Gameplay {
    public class ItemPlayerAction : PlayerAction {
        public int ItemId { get; }
        public int TargetPartyMemberId { get; }

        public ItemPlayerAction(int characterId, int targetPartyMemberId, int itemId) : base(characterId) {
            ItemId = itemId;
            TargetPartyMemberId = targetPartyMemberId;
        }
    }
}
