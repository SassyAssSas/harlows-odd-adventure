namespace Violoncello.Harlow.Gameplay {
    public class SkillPlayerAction : PlayerAction {
        public int SkillTargetId { get; private set; }
        public int SkillId { get; private set; }

        public SkillPlayerAction(int characterId, int skillTargetId, int skillId) : base(characterId) {
            SkillTargetId = skillTargetId;
            SkillId = skillId;
        }
    }
}
