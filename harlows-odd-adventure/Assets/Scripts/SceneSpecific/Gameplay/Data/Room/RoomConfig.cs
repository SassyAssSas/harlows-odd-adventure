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
        public Bounds[] Bounds { get; private set; }

        [field: SerializeField]
        public Difficulty Difficulty { get; private set; }

        [field: SerializeField]
        public EncounterLevelThreshold[] Encounters { get; private set; }

        [field: SerializeField]
        public Sprite EncounterBackground { get; private set; }

        public List<Encounter> GetEncountersForLevel(int level) {
            return Encounters.Where(p => p.MinLevel <= level)
                             .Select(p => p.Encounter)
                             .ToList();
        }

        [Serializable]
        public class EncounterLevelThreshold { 
            [field: SerializeField]
            public Encounter Encounter { get; private set; }

            [field: SerializeField]
            public int MinLevel { get; private set; }
        }
    }
}
