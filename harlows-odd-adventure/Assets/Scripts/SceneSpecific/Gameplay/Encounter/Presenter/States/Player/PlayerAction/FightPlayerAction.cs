namespace Violoncello.Harlow.Gameplay.Encounters {
    public class FightPlayerAction : PlayerAction {
        public int EnemyOrderId { get; private set; }
        public int EnemyFixedId { get; private set; }

        public FightPlayerAction(int characterId, int enemyOrderId, int enemyFixedId) : base(characterId) {
            EnemyOrderId = enemyOrderId;
            EnemyFixedId = enemyFixedId;
        }
    }
}
