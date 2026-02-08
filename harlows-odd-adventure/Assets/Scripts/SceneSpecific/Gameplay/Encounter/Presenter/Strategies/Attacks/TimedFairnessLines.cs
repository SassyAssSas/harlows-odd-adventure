using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [System.Serializable]
    public class TimedFairnessLines {
        [field: SerializeField, Min(0)]
        public int LinesAmount { get; private set; }

        [field: SerializeField, Min(0f)]
        public float SelectedLineBlockTimeSeconds { get; set; }

        [field: SerializeField, Min(0f)]
        public float NearbyRowsBlockTimeSeconds { get; set; }

        private double[] blockTimes;
        public IReadOnlyList<double> BlockTimes => blockTimes;

        public bool IsInitialized { get; private set; }

        public void Initialize() {
            blockTimes = new double[LinesAmount];

            IsInitialized = true;
        }
        
        public int SelectRandomIndexAndBlockLines() {
            if (!IsInitialized) {
                Debug.LogError("TimedFairnessLines wasn't initialized.");
                return -1;
            }

            var unblockedIds = Enumerable.Range(0, blockTimes.Length)
                                         .Where(i => blockTimes[i] <= Time.timeAsDouble)
                                         .ToList();

            if (unblockedIds.Count != 0) {
                var id = unblockedIds[Random.Range(0, unblockedIds.Count)];

                blockTimes[id] = Time.timeAsDouble + SelectedLineBlockTimeSeconds;

                if (id - 1 != -1) {
                    blockTimes[id - 1] = Time.timeAsDouble + NearbyRowsBlockTimeSeconds;
                }

                if (id + 1 != blockTimes.Length) {
                    blockTimes[id + 1] = Time.timeAsDouble + NearbyRowsBlockTimeSeconds;
                }

                return id;
            }

            return -1;
        }
    }
}
