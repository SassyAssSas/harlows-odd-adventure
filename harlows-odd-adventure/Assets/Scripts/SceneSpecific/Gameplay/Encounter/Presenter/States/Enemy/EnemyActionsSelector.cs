using System.Collections.Generic;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class EnemyActionsSelector {
        protected EncounterStrategy EncounterStrategy { get; }
        protected EncounterModel Model { get; }

        public EnemyActionsSelector(DefaultEncounterStrategy encounterStrategy, EncounterModel model) {
            EncounterStrategy = encounterStrategy;
            Model = model;
        }


        public abstract IList<EnemyActions> GetActions();
    }
}
