using System.Collections.Generic;
using System.Linq;
using Violoncello.Services.Generic;

namespace Violoncello.Services.Generic {
    public class SoundsGroup {
        public string Name => _soundGroupConfig.Name;

        public SoundsGroupConfig SoundGroupConfig => _soundGroupConfig;
        private readonly SoundsGroupConfig _soundGroupConfig;

        private readonly List<Sound> _sounds;

        public SoundsGroup(SoundsGroupConfig soundsGroupConfig) {
            _soundGroupConfig = soundsGroupConfig;
            _sounds = new();
        }

        public void AddSound(Sound sound) {
            _sounds.Add(sound);
        }

        public Sound GetSound(string soundName) {
            var sound = _sounds.FirstOrDefault(sound => sound.Name == soundName);

            if (sound == null) {
                throw new System.Exception($"Sound not found. SoundGroup: {Name} | Sound {soundName}");
            }

            return sound;
        }

        public bool TryGetSound(string soundName, out Sound sound) {
            sound = _sounds.FirstOrDefault(sound => sound.Name == soundName);

            return sound != null;
        }

        public void RemoveSound(string soundName) {
            _sounds.RemoveAll(sound => sound.Name == soundName);
        }
    }
}
