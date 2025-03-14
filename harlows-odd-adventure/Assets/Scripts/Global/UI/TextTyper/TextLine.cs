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
        public SoundConfig VoiceDubSoundConfig { get; private set; }

        [field: SerializeField]
        public SoundConfig TextSfxSoundConfig { get; private set; }

        public readonly bool HasVoiceDub => VoiceDubSoundConfig != null;
        public readonly bool HasTextSfx => TextSfxSoundConfig != null;

        public TextLine(string text, int charactersPerSecond, SoundConfig voiceDub = null, SoundConfig textSfx = null) {
            Text = text;
            CharactersPerSecond = charactersPerSecond;
            VoiceDubSoundConfig = voiceDub;
            TextSfxSoundConfig = textSfx;
        }
    }
}
