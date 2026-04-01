namespace Violoncello.Harlow.Gameplay.Encounters {
    public class SkillPlayerAction : PlayerAction {
        public SkillStrategy SkillStrategy { get; private set; }

        public SkillPlayerAction(int characterId, SkillStrategy skillStrategy) : base(characterId) {
            SkillStrategy = skillStrategy;
        }
    }
}
