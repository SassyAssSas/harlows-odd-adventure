using System.Collections.Generic;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EnemyActions {
        private List<FightEnemyAction> _fightActions;
        public IReadOnlyList<FightEnemyAction> FightActions => _fightActions;

        public EnemyActions(List<FightEnemyAction> fightActions) {
            _fightActions = fightActions;
        }
    }
}
