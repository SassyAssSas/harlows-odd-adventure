using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class EnemySkill : ScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField, TextArea(2, 2)]
        public string UsageText { get; private set; }

        [field: SerializeField]
        public int Cost { get; private set; }

        public abstract EnemySkillStrategy CreateEnemySkillStrategy();
    }
}
