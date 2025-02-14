using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "New Character", menuName = "Project/Character")]
    public class Character : GameData.IdentifiableScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string Class { get; private set; }

        [field: SerializeField]
        public RuntimeAnimatorController AnimatorController { get; private set; }

        [field: SerializeField]
        public Sprite MenuAvatar { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public SoulType Soul { get; private set; }

        [field: SerializeField]
        public Color AssociatedColor { get; private set; }

        [field: SerializeField]
        public SkillStrategy[] Skills { get; private set; }
    }
}
