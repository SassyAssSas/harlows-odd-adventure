using System;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [Serializable]
    public class DialogueLine {
        [field: SerializeField]
        public Sprite Avatar { get; private set; }

        [field: SerializeField, TextArea]
        public string Text { get; private set; }

        [field: SerializeField, Min(1)]
        public int CharactersPerSecond { get; private set; } = 25;

        [field: SerializeField]
        public SoundConfig Sound { get; private set; }

        [field: SerializeField]
        public SoundMode SoundMode { get; private set; }

        public bool HasSound => Sound != null;

        public DialogueLine(string text, int charactersPerSecond, Sprite avatar = null) {
            Text = text;
            CharactersPerSecond = charactersPerSecond;
            Avatar = avatar;
        }

        public DialogueLine(string text, int charactersPerSecond, SoundMode soundMode, SoundConfig sound, Sprite avatar = null) {
            Text = text;
            CharactersPerSecond = charactersPerSecond;
            Avatar = avatar;
            Sound = sound;
            SoundMode = soundMode;
        }
    }
}
