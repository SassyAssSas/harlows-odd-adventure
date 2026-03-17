using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New TrashcanEncounterStrategy", menuName = "Project/Encounters/Trashcan Strategy")]
    public class TrashcanEncounterStrategy : EncounterStrategy {
        [SerializeField]
        private Enemy _trashcan;
        
        public override IReadOnlyList<Enemy> GetEnemies() {
            return new List<Enemy>() { _trashcan };
        }

        public override EnemyActions GetEnemyActions() {
            throw new System.NotImplementedException();
        }

        protected override IEnumerator<Routine> OnPerformRoutine(HeapContainer<EncounterResult> result, CancellationToken cancellationToken) {
            yield break;            
        }
    }
}
