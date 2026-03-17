using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterModel {
        public EncounterStrategy Encounter { get; set; }

        public DoubleIdCollection<EnemyModel> Enemies { get; set; }
        public List<CharacterModelWrapper> PartyMembers { get; set; }

        private int _tensionPoints;
        public int TensionPoints { 
            get => _tensionPoints;
            set => _tensionPoints = Mathf.Clamp(value, 0, 100);
        }

        private int _enemyTensionPoints;
        public int EnemyTensionPoints {
            get => _enemyTensionPoints;
            set => _enemyTensionPoints = Mathf.Clamp(value, 0, 100);
        }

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
            EnemyTensionPoints = 0;
        }

        public class CharacterModelWrapper {
            public CharacterModel CharacterModel { get; }
            public bool IsDefending { get; set; }
            public bool IsTargeted { get; set; }
            public StatusEffectList StatusEffects { get; }

            public CharacterModelWrapper(CharacterModel charactererModel) {
                CharacterModel = charactererModel;
                StatusEffects = new();
            }
        }
    }
}
