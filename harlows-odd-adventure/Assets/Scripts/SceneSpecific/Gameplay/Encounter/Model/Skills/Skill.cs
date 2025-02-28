using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Skill", menuName = "Project/Skill")]
    public class Skill : ScriptableObject {
        [field: Header("Info")]
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string ShortName { get; private set; }

        [field: SerializeField, TextArea]
        public string Description { get; private set; }

        [field: SerializeField]
        public string ShortDescription { get; private set; }

        [field: SerializeField]
        public int TensionPointsCost { get; private set; }

        [field: SerializeField]
        public int ManaCost { get; private set; }

        [field: SerializeField, TextArea]
        public int UnlockLevel { get; private set; }

        [field: Header("Reticles")]
        [field: SerializeField]
        public int ReticlesAmount { get; private set; }

        [field: SerializeField]
        public float ReticleSpawnDelaySecond { get; private set; }

        [field: SerializeField]
        public SoundConfig ReticleHitSound { get; private set; }

        [field: SerializeField]
        public SoundConfig LastReticleHitSound { get; private set; }

        [field: Header("Effect")]
        [field: SerializeField]
        public SoundConfig EffectSound { get; private set; }

        [field: SerializeField]
        public RuntimeAnimatorController Animator { get; private set; }

        [field: SerializeField]
        public Sprite NoEffectIcon { get; private set; }

        [field: SerializeField]
        public Sprite EffectIcon { get; private set; }

        [field: SerializeField]
        public SkillTarget Target { get; private set; }

        [field: SerializeField]
        public float HealthAffector { get; private set; }

        [field: SerializeField]
        public float ManaAffector { get; private set; }

        [field: SerializeField]
        public StatusEffect StatusEffects { get; private set; }

        [field: SerializeField]
        public float StatusEffectChance { get; private set; }

        private void OnValidate() {
            TensionPointsCost = Mathf.Clamp(TensionPointsCost, 0, 100);
            ManaCost = Mathf.Clamp(ManaCost, 0, 100);
            StatusEffectChance = Mathf.Clamp01(StatusEffectChance);
        }
    }
}
