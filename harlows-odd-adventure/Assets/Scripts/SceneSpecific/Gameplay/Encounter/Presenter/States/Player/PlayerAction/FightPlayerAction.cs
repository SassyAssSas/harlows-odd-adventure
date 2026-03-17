namespace Violoncello.Harlow.Gameplay.Encounters {
    public class FightPlayerAction : PlayerAction {
        public int EnemyOrderId { get; private set; }

        public FightPlayerAction(int characterId, int enemyOrderId) : base(characterId) {
            EnemyOrderId = enemyOrderId;
        }
    }
}
