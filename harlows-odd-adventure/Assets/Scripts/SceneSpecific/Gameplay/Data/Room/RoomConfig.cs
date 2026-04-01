using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Room", menuName = "Project/Room")]
    public class Room : GameData.IdentifiableScriptableObject {
#if UNITY_EDITOR
        [SerializeField]
        private UnityEditor.SceneAsset _scene;

        public void OnValidate() {
            if (_scene != null) {
                SceneName = _scene.name;
            }
        }
#endif
        [field: SerializeField]
        public string SceneName { get; private set; }

        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public SoundConfig Music { get; private set; }

        [field: Header("Camera")]
        [field: SerializeField]
        public Bounds[] Bounds { get; private set; }

        [field: SerializeField]
        public bool EnableCameraStaticOverlay { get; private set; } = true;

        [field: SerializeField]
        public bool EnableMinimapOverlay { get; private set; } = true;

        [field: Header("Special")]
        [field: SerializeField]
        public bool EnableSaving { get; private set; } = true;

        [field: Header("Encounters")]
        [field: SerializeField]
        public Difficulty Difficulty { get; private set; }

        [field: SerializeField]
        public ConditionalEncounter[] Encounters { get; private set; }

        [field: SerializeField]
        public Sprite EncounterBackground { get; private set; }

        [field: SerializeField]
        public int AverageWalkDistanceForEncounter { get; private set; }

        [field: SerializeField]
        public int WalkDistanceForEncounterMargin { get; private set; }

        [field: SerializeField]
        public int IncreaseAverageDistanceAtLevel { get; private set; }

        private void Reset() {
            EnableCameraStaticOverlay = true;
            EnableMinimapOverlay = true;
        }

        public List<EncounterStrategy> GetFilteredEncounters(SessionModel sessionModel) {
            return Encounters.Where(c => c.FitsCondition(sessionModel))
                             .Select(c => c.Encounter)
                             .ToList();
        }

        [Serializable]
        public class ConditionalEncounter { 
            [field: SerializeField]
            public EncounterStrategy Encounter { get; private set; }
            
            [field: Header("Initial conditions")]
            [field: SerializeField]
            [field: Tooltip("Minimum level required for this encounter to happen.")]
            public int MinLevel { get; private set; }

            [field: SerializeField]
            [field: Tooltip("Minimum party members amount required for this encounter to happen.")]
            public int MinPartyMembersAmount { get; private set; }

            [field: SerializeField]
            [field: Tooltip("All - all initial conditions have to be fulfilled for the encounter to happen.\nAny - at least one initial condition has to be fulfilled for the encounter to happen.")]
            public ConditionsFulfillment Fulfillment { get; private set; }

            [field: Header("Blocks")]
            [field: SerializeField]
            [field: Tooltip("If at least one party member has a level higher than this - encounter won't happen.")]
            public int MaxLevel { get; private set; }

            [field: SerializeField]
            [field: Tooltip("If the player party has more members than this value - encounter won't happen.")]
            public int MaxPartyMembersAmount { get; private set; }

            public bool FitsCondition(SessionModel sessionModel) {
                var minPartyMembersFulfilled = sessionModel.PartyMembers.Count >= MinPartyMembersAmount;
                var minLevelFulfilled = sessionModel.PartyMembers.Any(m => m.Level >= MinLevel);

                var maxLevelFulfilled = sessionModel.PartyMembers.Any(m => m.Level <= MaxLevel);
                var maxPartyMembersFulfilled = sessionModel.PartyMembers.Count <= MaxPartyMembersAmount;

                return Fulfillment switch {
                    ConditionsFulfillment.All => minPartyMembersFulfilled && minLevelFulfilled && maxLevelFulfilled && maxPartyMembersFulfilled,
                    ConditionsFulfillment.Any => (minPartyMembersFulfilled || minLevelFulfilled) && maxLevelFulfilled && maxPartyMembersFulfilled,
                    _ => throw new NotImplementedException($"Unhandled case: {Fulfillment}"),
                };
            }

            public enum ConditionsFulfillment {
                All = 0,
                Any = 1
            }
        }
    }
}
