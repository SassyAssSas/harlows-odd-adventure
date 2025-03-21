using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Ally Targeted Skill", menuName = "Project/Ally Targeted Skill")]
    public class HealSkill : Skill {
        [field: SerializeField]
        public bool AffectAllAllies { get; private set; }

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel,CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            throw new System.NotImplementedException();
        }
    }
}
