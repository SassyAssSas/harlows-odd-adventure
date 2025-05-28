using System.Collections.Generic;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterModel {
        public DoubleIdCollection<EnemyModel> Enemies { get; set; }
        public DoubleIdCollection<CharacterModelWrapper> PartyMembers { get; set; }

        public int TensionPoints { get; set; }
        public int FleeAttempts { get; set; }

        public EncounterModel() {
            Enemies = new();
            PartyMembers = new();

            FleeAttempts = 0;
            TensionPoints = 0;
        }

        public void Reset() {
            Enemies.Clear();
            PartyMembers.Clear();

            FleeAttempts = 0;
            TensionPoints = 0;
        }

        public class CharacterModelWrapper {
            public CharacterModel Model { get; }
            public bool IsDefending { get; set; }
            public bool IsTargeted { get; set; }
            public List<StatusEffect> StatusEffects { get; }

            public CharacterModelWrapper(CharacterModel charactererModel) {
                Model = charactererModel;
                StatusEffects = new();
            }
        }
    }
}
