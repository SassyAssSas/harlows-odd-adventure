using System;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [Serializable]
    public struct TextLine {
        [field: SerializeField, TextArea]
        public string Text { get; private set; }

        [field: SerializeField]
        public int CharactersPerSecond { get; private set; }

        [field: SerializeField]
        public bool Skippable { get; private set; }

        [field: SerializeField]
        public SoundConfig Sound { get; private set; }

        [field: SerializeField]
        public SoundMode SoundMode { get; private set; }

        public readonly bool HasSound => Sound != null;

        public TextLine(string text, int charactersPerSecond, bool skippable, SoundConfig soundConfig, SoundMode soundMode) {
            Text = text;
            CharactersPerSecond = charactersPerSecond;
            Skippable = skippable;
            Sound = soundConfig;
            SoundMode = soundMode;
        }
    }
}
