using Newtonsoft.Json;

namespace Violoncello.Bluename {
    public class SettingsSaveData {
        [JsonProperty("autorun")]
        public bool AutoRun { get; set; }

        [JsonProperty("music-volume")]
        public int MusicVolume { get; set; }

        [JsonProperty("sound-volume")]
        public int SoundVolume { get; set; }

        [JsonProperty("voice-volume")]
        public int VoiceVolume { get; set; }

        public static SettingsSaveData CreateDefault() {
            return new() {
                AutoRun = false,
                MusicVolume = 100,
                SoundVolume = 100,
                VoiceVolume = 100
            };
        }
    }
}
