using UnityEditor.Animations;
using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "New Character", menuName = "Project/Character")]
    public class Character : IdentifiableScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public AnimatorController AnimatorController { get; private set; }

        [field: SerializeField]
        public Sprite MenuAvatar { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public SoulType Soul { get; private set; }

        [field: SerializeField]
        public Color AssociatedColor { get; private set; }
    }
}
