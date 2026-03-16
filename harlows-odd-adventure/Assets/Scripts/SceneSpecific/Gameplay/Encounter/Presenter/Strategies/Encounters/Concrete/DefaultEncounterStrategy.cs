using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class DefaultEncounterStrategy : EncounterStrategy {
        [SerializeField]
        private List<Enemy> _enemies = new();

        public override IReadOnlyList<Enemy> GetEnemies() {
            return _enemies;
        }

        protected override IEnumerator<Routine> OnPerformRoutine(HeapContainer<EncounterResult> result, CancellationToken cancellationToken) {
            var turnResult = new HeapContainer<EncounterTurnResult>();

            var turn = 0;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(DefaultPlayerTurnState.PerformRoutine(this, turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                yield return Routine.WaitForSubroutine(DefaultEnemyTurnState.PerformRoutine(this, turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                turn++;
            }
        }
    }
}
