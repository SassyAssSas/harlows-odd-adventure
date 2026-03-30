using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterModel {
        public EncounterStrategy Encounter { get; set; }

        public DoubleIdCollection<EnemyModel> Enemies { get; set; }
        public List<CharacterModelWrapper> PartyMembers { get; set; }

        private float _tensionPoints;
        public float TensionPoints { 
            get => _tensionPoints;
            set {
                _tensionPoints = Mathf.Clamp(value, 0, 100);
                RoundTensionPoints = Mathf.FloorToInt(_tensionPoints);
            }
        }

        public int RoundTensionPoints { get; private set; } 

        private int _enemyTensionPoints;
        public int EnemySkillPoints {
            get => _enemyTensionPoints;
            set {
                _enemyTensionPoints = Mathf.Clamp(value, 0, 100);
                Debug.Log(_enemyTensionPoints);
            }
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
            EnemySkillPoints = 0;
        }

        public List<int> GetActiveEnemiesFixedIds() {
            return Enemies.Where(e => !e.Item.StatusEffects.Any(s => s.Config.Effects.HasFlag(Effect.SkipTurn)))
                          .Select(e => e.FixedId)
                          .ToList();
        }

        public List<int> GetActivePartyMembersIds() {
            var ids = new List<int>();

            for (int i = 0; i < PartyMembers.Count; i++) {
                if (PartyMembers[i].CharacterModel.Health > 0 && !PartyMembers[i].StatusEffects.HasEffect(Effect.SkipTurn)) {
                    ids.Add(i);
                }
            }

            return ids;
        }

        public List<int> GetAlivePartyMembersIds() {
            var ids = new List<int>();

            for (int i = 0; i < PartyMembers.Count; i++) {
                if (PartyMembers[i].CharacterModel.Health > 0) {
                    ids.Add(i);
                }
            }

            return ids;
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
