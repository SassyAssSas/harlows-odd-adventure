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
        public float TextSfxMinDelaySeconds { get; private set; }

        [field: SerializeField]
        public SoundConfig VoiceDubSoundConfig { get; private set; }

        [field: SerializeField]
        public SoundConfig TextSfxSoundConfig { get; private set; }

        [field: SerializeField]
        public SoundConfig[] ExtraTextSfxSoundsConfigs { get; private set; }

        public readonly bool HasVoiceDub => VoiceDubSoundConfig != null;
        public readonly bool HasTextSfx => TextSfxSoundConfig != null;
        public readonly int TotalTextSfxSoundsAmount => HasTextSfx
            ? (ExtraTextSfxSoundsConfigs?.Length ?? 0) + 1
            : (ExtraTextSfxSoundsConfigs?.Length ?? 0);

        public TextLine(string text, int charactersPerSecond, float textSfxMinDelaySeconds = 0f, SoundConfig voiceDub = null, SoundConfig textSfx = null, params SoundConfig[] extraTextSfx) {
            Text = text;
            CharactersPerSecond = charactersPerSecond;
            TextSfxMinDelaySeconds = textSfxMinDelaySeconds; 
            VoiceDubSoundConfig = voiceDub;
            TextSfxSoundConfig = textSfx;
            ExtraTextSfxSoundsConfigs = extraTextSfx ?? Array.Empty<SoundConfig>();
        }

        public readonly SoundConfig GetTextSFX(int id) {
            if (HasTextSfx) {
                return id == 0
                    ? TextSfxSoundConfig
                    : ExtraTextSfxSoundsConfigs[id - 1];
            }

            return ExtraTextSfxSoundsConfigs[id];
        } 
    }
}
