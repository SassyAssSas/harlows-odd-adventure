using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Enemy Targeted Skill", menuName = "Project/Enemy Targeted Skill")]
    public class EnemyTargetedSkill : Skill {
        [field: Header("Enemy targeted")]
        [field: SerializeField]
        public SoundConfig EffectSound { get; private set; }

        [field: SerializeField]
        public AnimationClip AnimationClip { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public float HealthAffector { get; private set; }

        [field: SerializeField]
        public bool HealthAffectorInPercentage { get; private set; }

        [field: SerializeField]
        public bool AffectAllEnemies { get; private set; }

        private void OnValidate() {
            HealthAffector = HealthAffectorInPercentage
                ? Mathf.Clamp(HealthAffector, 0, 100)
                : Mathf.Min(0, HealthAffector);
        }
    }
}
