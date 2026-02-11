using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [System.Serializable]
    public class DistanceFairnessSystem {
        [field: SerializeField]
        public int Length { get; set; }

        [field: SerializeField]
        public int MaxDistanceInclusive { get; set; }

        public DistanceFairnessSystem() {
            
        }

        public DistanceFairnessSystem(int length, int maxDistanceInclusive) {
            Length = length;
            MaxDistanceInclusive = maxDistanceInclusive;
        }

        public int GetRandomAroundId(int id) {
            var startInclusive = id - MaxDistanceInclusive < 0
                ? 0
                : id - MaxDistanceInclusive;

            var endExclusive = id + MaxDistanceInclusive >= Length
                ? Length
                : id + MaxDistanceInclusive + 1;

            var randomId = Random.Range(startInclusive, endExclusive - 1);

            return randomId < id ? randomId : randomId + 1;
        }
    }
}
