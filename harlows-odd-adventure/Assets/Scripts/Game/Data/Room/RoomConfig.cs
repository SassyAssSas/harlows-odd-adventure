using UnityEngine;
using Violoncello.Bluename.Encounters;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "New Room", menuName = "Project/Room")]
    public class Room : GameData.IdentifiableScriptableObject {
#if UNITY_EDITOR
        [SerializeField]
        private UnityEditor.SceneAsset _scene;
#endif
        [field: SerializeField]
        public string SceneName { get; private set; }

        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public Bounds[] Bounds { get; private set; }

        [field: SerializeField]
        public Difficulty Difficulty { get; private set; }

        [field: SerializeField]
        public Encounter[] Encounters { get; private set; }

        [field: SerializeField]
        public Sprite EncounterBackground { get; private set; }

        public void OnValidate() {
            if (_scene != null) {
                SceneName = _scene.name;
            }
        }
    }
}
