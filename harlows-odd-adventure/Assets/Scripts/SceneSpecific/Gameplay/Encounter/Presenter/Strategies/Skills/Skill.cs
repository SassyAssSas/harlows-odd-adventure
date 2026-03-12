using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Skill : ScriptableObject {
        [field: Header("Info")]
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string ShortName { get; private set; }

        [field: SerializeField, TextArea]
        public string Description { get; private set; }

        [field: SerializeField, TextArea(2, 2)]
        public string UsageText { get; private set; }

        [field: SerializeField]
        public int TensionPointsCost { get; private set; }

        [field: SerializeField]
        public int ManaCost { get; private set; }

        [field: SerializeField]
        public int UnlockLevel { get; private set; }

        [field: SerializeField]
        public StatusEffectConfig StatusEffect { get; private set; }

        [field: SerializeField]
        public float StatusEffectChance { get; private set; }

        protected virtual void OnValidate() {
            TensionPointsCost = Mathf.Clamp(TensionPointsCost, 0, 100);
            ManaCost = Mathf.Clamp(ManaCost, 0, 100);
            StatusEffectChance = Mathf.Clamp01(StatusEffectChance);
        }

        public abstract SkillStrategy CreateStrategy(
            EncounterView view,
            EncounterModel model,
            SessionModel sessionModel,
            CharacterModel characterModel,
            AudioPlayer audioPlayer, 
            EncounterAudioConfig audioConfig
        );
    }
}
