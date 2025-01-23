using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "Dialogue", menuName = "Project/Dialogue", order = 0)]
    public class Dialogue : ScriptableObject {
        [field: SerializeField]
        public DialogueLine[] Lines { get; private set; }
    }
}
