using System;
using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New Encounter", menuName = "Project/Encounters/Encounter")]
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
        public Enemy[] Enemies { get; private set; }

        [field: SerializeField]
        public ItemDropTable ItemDropTable { get; private set; }

        [field: Header("Special")] // TODO: why is it here
        [field: SerializeField]
        public DialogueLine[] HarlowInsults { get; private set; }

        [Serializable]
        public class Enemy {
            [field: SerializeField]
            public EnemyConfig Config { get; private set; }

            [field: SerializeField]
            public int Level { get; private set; }

            [field: SerializeField]
            public Vector2 Position { get; private set; }
            public Vector3 Position3D => (Vector3)Position;

            [field: SerializeField]
            public int Priority { get; private set; }
        }
    }
}
