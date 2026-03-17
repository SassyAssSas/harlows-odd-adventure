using System.Linq;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New DefaultEncounterStrategy", menuName = "Project/Encounters/Default Strategy")]
    public class DefaultEncounterStrategy : EncounterStrategy {
        [SerializeField]
        private List<Enemy> _enemies = new();

        public override IReadOnlyList<Enemy> GetEnemies() {
            return _enemies;
        }

        public override EnemyActions GetEnemyActions() {
            var activeEnemiesIds = Model.Enemies.Where(e => !e.Item.StatusEffects.Any(s => s.Config.Effects.HasFlag(Effect.SkipTurn)))
                                                .Select(e => e.FixedId)
                                                .ToList();

            var aliveCharacterdsIds = new List<int>();

            for (int i = 0; i < Model.PartyMembers.Count; i++) {
                if (Model.PartyMembers[i].CharacterModel.Health > 0) {
                    aliveCharacterdsIds.Add(i);
                }
            }

            var pairs = new List<FightEnemyAction>();

            foreach (var enemyFixedId in activeEnemiesIds) {
                var enemyModel = Model.Enemies.GetAtFixedId(enemyFixedId);

                var characterId = enemyModel.StatusEffects.HasEffect(Effect.HarlowBait)
                    ? 0
                    : aliveCharacterdsIds[Random.Range(0, aliveCharacterdsIds.Count)];

                if (Model.PartyMembers[characterId].StatusEffects.HasEffect(Effect.HarlowCover)) {
                    characterId = 0;
                }

                pairs.Add(new(enemyFixedId, characterId));
            }
            
            return new EnemyActions(pairs);
        }

        protected override IEnumerator<Routine> OnPerformRoutine(HeapContainer<EncounterResult> result, CancellationToken cancellationToken) {
            var turnResult = new HeapContainer<EncounterTurnResult>();

            var turn = 0;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(PlayerTurnState.PerformRoutine(this, turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                yield return Routine.WaitForSubroutine(EnemyTurnState.PerformRoutine(this, turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                turn++;
            }
        }
    }
}
