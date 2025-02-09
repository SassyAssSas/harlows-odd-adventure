using UnityEngine;
using Violoncello.Bluename.Encounters;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "New Room", menuName = "Project/Room")]
    public class Room : GameData.IdentifiableScriptableObject {
        [field: SerializeField]
        public UnityEditor.SceneAsset Scene { get; private set; }

        [field: SerializeField]
        public Vector2 Center { get; set; }

        [field: SerializeField]
        public Vector2 Size { get; set; }

        [field: SerializeField]
        public Difficulty Difficulty { get; private set; }

        [field: SerializeField]
        public Encounter[] Encounters { get; private set; }

        [field: SerializeField]
        public Sprite EncounterBackground { get; private set; }
    }
}
