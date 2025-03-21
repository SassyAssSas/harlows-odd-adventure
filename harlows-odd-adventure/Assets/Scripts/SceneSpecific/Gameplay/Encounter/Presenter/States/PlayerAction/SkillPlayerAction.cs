using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    public class SkillPlayerAction : PlayerAction {
        public SkillStrategy SkillStrategy { get; private set; }

        public SkillPlayerAction(int characterId, SkillStrategy skillStrategy) : base(characterId) {
            SkillStrategy = skillStrategy;
        }
    }
}
