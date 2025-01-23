using System;
using UnityEngine;

namespace Violoncello.Bluename {
    [Serializable]
    public class DialogueLine {
        [field: SerializeField]
        public Sprite Avatar { get; private set; }

        [field: SerializeField, TextArea]
        public string Text { get; private set; }

        [field: SerializeField, Min(1)]
        public float TextPlaybackSpeed { get; private set; }

        [field: SerializeField]
        public bool HasSound { get; private set; }

        [field: SerializeField]
        public SoundConfig Sound { get; private set; }
    }
}
