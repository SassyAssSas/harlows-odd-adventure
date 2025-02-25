using System.Collections.Generic;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterModel {
        public DoubleIdCollection<EnemyModel> Enemies { get; set; }
        public DoubleIdCollection<CharacterModelWrapper> PartyMembers { get; set; }

        public int FleeAttempts { get; set; }

        public EncounterModel() {
            Enemies = new();
            PartyMembers = new();
        }

        public void Clear() {
            Enemies.Clear();
            PartyMembers.Clear();

            FleeAttempts = 0;
        }

        public class CharacterModelWrapper {
            public CharacterModel CharacterModel { get; }
            public bool IsDefending { get; set;  }
            public List<StatusEffect> StatusEffects { get; }
            
            public CharacterModelWrapper(CharacterModel charactererModel) {
                CharacterModel = charactererModel;
                StatusEffects = new();
            }
        }
    }
}
