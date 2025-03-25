namespace Violoncello.Harlow.Gameplay {
    public abstract class PlayerAction {
        public int CharacterOrderId { get; private set; }

        public PlayerAction(int characterId) {
            CharacterOrderId = characterId;
        }        
    }
}
