using System;
using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(menuName = "Project/Encounter", fileName = "New Encounter")]
    public class Encounter : ScriptableObject {
        [field: SerializeField]
        public SoundConfig MusicBuildup { get; private set; }

        [field: SerializeField]
        public SoundConfig MusicLoop { get; private set; }

        [field: SerializeField]
        public Dialogue IntroDialogue { get; private set; }

        [field: SerializeField]
        public TextLine IntroTextLine { get; private set; }

        [field: SerializeField]
        public TextLine[] TextPool { get; private set; }

        [field: SerializeField]
        public Sprite Background { get; private set; }

        [field: SerializeField]
        public bool OverrideRoomBackground { get; private set; }

        [field: SerializeField]
        public EnemyPositionPair[] Enemies { get; private set; }

        [field: SerializeField]
        public AttackStrategy[] Attacks { get; private set; }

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
