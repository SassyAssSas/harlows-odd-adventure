using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu()]
    public class Room : IdentifiableScriptableObject {
        [field: SerializeField]
        public Vector2 Center { get; set; }

        [field: SerializeField]
        public Vector2 Size { get; set; }

        [field: SerializeField]
        public Difficulty Difficulty { get; private set; }

        [field: SerializeField]
        public Encounter[] Encounters { get; private set; }
    }
}
