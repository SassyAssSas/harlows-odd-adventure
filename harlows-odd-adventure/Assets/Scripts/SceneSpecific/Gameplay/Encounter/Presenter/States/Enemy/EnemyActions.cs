using System.Collections.Generic;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EnemyActions {
        public List<FightEnemyAction> FightActions { get; }
        public List<SkillEnemyAction> SkillActions { get; }

        public EnemyActions() {
            FightActions = new();
            SkillActions = new();
        }

        public bool Any() {
            return FightActions.Count > 0 || SkillActions.Count > 0;
        }
    }
}
