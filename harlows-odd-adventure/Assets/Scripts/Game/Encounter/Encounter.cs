using System;
using UnityEngine;

namespace Violoncello.Bluename.Encounters {
    [CreateAssetMenu(menuName = "Project/Encounter", fileName = "New Encounter")]
    public class Encounter : ScriptableObject {
        [field: SerializeField]
        public SoundConfig Music { get; private set; }

        [field: SerializeField, TextArea]
        public Dialogue IntroDialogue { get; private set; }

        [field: SerializeField, TextArea]
        public string IntroText { get; private set; }

        [field: SerializeField, TextArea]
        public string[] TextPool { get; private set; }

        [field: SerializeField]
        public Sprite Background { get; private set; }

        [field: SerializeField]
        public EnemyPositionPair[] Enemies { get; private set; }

        [Serializable]
        public class EnemyPositionPair {
            [field: SerializeField]
            public EnemyConfig EnemyConfig { get; private set; }

            [field: SerializeField]
            public Vector2 Position { get; private set; }

            public Vector3 Position3D => (Vector3)Position;
        }
    }
}
