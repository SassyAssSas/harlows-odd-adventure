using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class EnemyTurnStrategy {
        protected EncounterStrategy Encounter { get; private set; }
        protected int Turn { get; private set; }

        public IEnumerator<Routine> PerformRoutine(EncounterStrategy encounter, int turn, HeapContainer<EncounterTurnResult> result, CancellationToken cancellationToken = default) {
            Encounter = encounter;
            Turn = turn;

            yield return Routine.WaitForSubroutine(OnPerformRoutine(result, cancellationToken));
        }

        public abstract List<EnemyConfig> GetEnemies(); 

        protected abstract IEnumerator<Routine> OnPerformRoutine(HeapContainer<EncounterTurnResult> result, CancellationToken cancellationToken);
    }
}
