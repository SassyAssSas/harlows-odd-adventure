using UnityEngine;

namespace Violoncello.Bluename {
    public abstract class EnemyTargetSkillStragegy : SkillStrategy {
        [field: SerializeField]
        protected Sprite NoEffectIcon { get; private set; }

        [field: SerializeField]
        protected Sprite EffectIcon { get; private set; }

        public void Initialize() {
            
        }
    }
}
