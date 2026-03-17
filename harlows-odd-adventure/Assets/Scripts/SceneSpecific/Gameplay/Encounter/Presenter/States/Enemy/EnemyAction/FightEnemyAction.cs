namespace Violoncello.Harlow.Gameplay.Encounters {
    public class FightEnemyAction {
        public int EnemyOrderId { get; }
        public int PartyMemberOrderId { get; }

        public FightEnemyAction(int enemyOrderId, int partyMemberId) {
            EnemyOrderId = enemyOrderId;
            PartyMemberOrderId = partyMemberId;
        }
    }
}
