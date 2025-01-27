using UnityEngine;

namespace Violoncello.Bluename {
    public abstract class Item : ScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string ShortName { get; private set; }

        [field: SerializeField, TextArea]
        public string Description { get; private set; }
    }
}
