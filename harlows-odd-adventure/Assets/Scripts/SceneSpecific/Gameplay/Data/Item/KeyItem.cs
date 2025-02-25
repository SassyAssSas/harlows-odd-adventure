using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Key Item", menuName = "Project/Items/Key")]
    public class KeyItem : Item {
        [field: SerializeField]
        public DialogueLine UseDialogueLine { get; private set; }
    }
}
