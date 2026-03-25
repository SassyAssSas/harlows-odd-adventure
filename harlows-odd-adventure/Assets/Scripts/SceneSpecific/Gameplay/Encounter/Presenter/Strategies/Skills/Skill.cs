using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Skill : ScriptableObject {
        [field: Header("Names")]
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string SpacelessName { get; private set; }

        [field: Header("Descriptions")]
        [field: SerializeField, TextArea]
        public string Description { get; private set; }

        [field: SerializeField, TextArea]
        public string StatMenuDescription { get; private set; }

        [field: Header("Action Text")]
        [field: SerializeField, TextArea(2, 2)]
        public string ActionText { get; private set; }

        [field: Header("Result Text")]
        [field: SerializeField]
        public bool AppendResultText { get; private set; }

        [field: SerializeField]
        public string SuccessText { get; private set; }

        [field: SerializeField]
        public string FailureText { get; private set; }

        [field: Header("Cost")]
        [field: SerializeField]
        public int TensionPointsCost { get; private set; }

        [field: SerializeField]
        public int ManaCost { get; private set; }
        
        protected virtual void OnValidate() {
            TensionPointsCost = Mathf.Clamp(TensionPointsCost, 0, 100);
            ManaCost = Mathf.Clamp(ManaCost, 0, 100);
        }

        public abstract SkillStrategy CreateStrategy(
            EncounterView view,
            EncounterModel model,
            SessionModel sessionModel,
            CharacterModel characterModel,
            AudioPlayer audioPlayer, 
            EncounterAudioConfig audioConfig
        );

        public virtual bool BlockSelection(SessionModel sessionModel, EncounterModel encounterModel) {
            return false;
        }
    }
}
