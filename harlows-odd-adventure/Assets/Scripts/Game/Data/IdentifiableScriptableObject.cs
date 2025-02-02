using UnityEngine;

namespace Violoncello.Bluename {
    public abstract class IdentifiableScriptableObject : ScriptableObject {
        [field: SerializeField]
        public int Id { get; set; }
    }
}
