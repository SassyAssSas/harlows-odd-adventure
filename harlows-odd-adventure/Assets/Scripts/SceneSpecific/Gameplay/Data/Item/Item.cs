using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Item : GameData.IdentifiableScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string ShortName { get; private set; }

        [field: SerializeField]
        public string ShortestName { get; private set; }

        [field: SerializeField]
        public DialogueLine Description { get; private set; }
    }
}
