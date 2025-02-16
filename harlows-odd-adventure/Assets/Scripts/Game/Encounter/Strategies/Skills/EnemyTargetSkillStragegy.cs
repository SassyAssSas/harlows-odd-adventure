using UnityEngine;

namespace Violoncello.Bluename {
    public abstract class EnemyTargetSkillStragegy : SkillStrategy {
        [field: SerializeField]
        public Sprite NoEffectIcon { get; private set; }

        [field: SerializeField]
        public Sprite EffectIcon { get; private set; }

        [field: SerializeField]
        public int ReticlesAmount { get; private set; }

        [field: SerializeField]
        public float FirstReticleSpawnDelaySecond { get; private set; }

        [field: SerializeField]
        public float ReticleSpawnDelaySecond { get; private set; }

        [field: SerializeField, Range(0f, 1f)]
        public float Chance { get; private set; }

        private float _accuracy;
        /// <summary>
        /// Clamped between 0.0 and 1.0 inclusively.
        /// </summary>
        public float Accuracy {
            get => _accuracy;
            set {
                _accuracy = Mathf.Clamp01(value);   
            }
        }

        public abstract int SelectedEnemyOrderId { get; }
    }
}
