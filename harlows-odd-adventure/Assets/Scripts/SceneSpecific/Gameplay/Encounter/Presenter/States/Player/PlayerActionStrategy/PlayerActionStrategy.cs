using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class PlayerActionStrategy<T> where T : PlayerAction {
        protected EncounterView View { get; private set; }
        protected EncounterModel Model { get; private set; }

        public PlayerActionStrategy(EncounterView view, EncounterModel model) {
            View = view;
            Model = model;
        }

        public abstract IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken, params T[] actions);
    }
}
