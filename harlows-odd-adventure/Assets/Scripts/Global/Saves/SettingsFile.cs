using Newtonsoft.Json;

namespace Violoncello.Harlow.Global.Saves {
    public class SettingsFile {
        [JsonProperty("autorun")]
        public bool AutoRun { get; set; }

        [JsonProperty("music-volume")]
        public int MusicVolume { get; set; }

        [JsonProperty("sfx-volume")]
        public int SfxVolume { get; set; }

        [JsonProperty("voice-volume")]
        public int VoiceVolume { get; set; }

        [JsonProperty("window-scale")]
        public int WindowScale { get; set; }

        [JsonProperty("fps-mode")]
        public int FpsMode { get; set; }

        [JsonProperty("tts-voice-dubbing")]
        public bool TTSVoiceDubbing { get; set; }
    }
}
