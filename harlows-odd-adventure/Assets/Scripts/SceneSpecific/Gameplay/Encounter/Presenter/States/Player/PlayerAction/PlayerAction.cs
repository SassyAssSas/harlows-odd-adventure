namespace Violoncello.Harlow.Gameplay {
    public abstract class PlayerAction {
        public int CharacterId { get; private set; }

        public PlayerAction(int characterId) {
            CharacterId = characterId;
        }        
    }
}
