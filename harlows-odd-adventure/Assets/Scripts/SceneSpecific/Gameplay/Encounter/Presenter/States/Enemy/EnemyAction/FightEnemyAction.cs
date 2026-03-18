namespace Violoncello.Harlow.Gameplay.Encounters {
    public class FightEnemyAction {
        public int EnemyFixedId { get; }
        public int PartyMemberId { get; set; }

        public FightEnemyAction(int enemyFixedId, int partyMemberId) {
            EnemyFixedId = enemyFixedId;
            PartyMemberId = partyMemberId;
        }
    }
}
