using UnityEngine;

namespace Violoncello.Bluename {
    public class Settings {
        public bool AutoRun { get; set; }

        private float _musicVolume;
        /// <summary>
        /// Clamped between 0.0 and 1.0
        /// </summary>
        public float MusicVolume {
            get => _musicVolume;
            set => _musicVolume = Mathf.Clamp01(value);
        }

        private float _sfxVolume;
        /// <summary>
        /// Clamped between 0.0 and 1.0
        /// </summary>
        public float SfxVolume {
            get => _sfxVolume;
            set => _sfxVolume = Mathf.Clamp01(value);
        }
    }
}
