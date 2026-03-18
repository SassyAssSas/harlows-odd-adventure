namespace Violoncello.Harlow.Gameplay.Encounters {
    public class SkillEnemyAction {
        public int EnemyFixedId { get; }
        public EnemySkillStrategy SkillStrategy { get; }

        public SkillEnemyAction(int enemyFixedId, EnemySkillStrategy skill) {
            EnemyFixedId = enemyFixedId;
            SkillStrategy = skill;
        }
    }
}
