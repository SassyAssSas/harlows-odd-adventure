using UnityEngine;

namespace Violoncello.Bluename {
    public class Room : MonoBehaviour {
        [field: SerializeField]
        public Vector2 Center { get; set; }

        [field: SerializeField]
        public Vector2 Size { get; set; }

        [field: SerializeField]
        public Difficulty Difficulty { get; private set; }

        public void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(Center, (Vector3)Size + Vector3.forward);
        }
    }
}
