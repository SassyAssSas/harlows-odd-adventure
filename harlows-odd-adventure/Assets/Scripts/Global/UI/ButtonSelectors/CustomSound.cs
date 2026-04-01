namespace Violoncello.Harlow.Global.UI {
    public class CustomSound {
        public static CustomSound NoSound => new(null);
        public static CustomSound DefaultSound => new(true);

        public bool PlayDefaultSound { get; private set; }
        public SoundConfig SoundConfig { get; private set; }

        public bool HasSound => PlayDefaultSound || SoundConfig != null;

        public CustomSound(SoundConfig soundConfig) {
            PlayDefaultSound = false;
            SoundConfig = soundConfig;
        }

        private CustomSound(bool playDefaultSound) {
            PlayDefaultSound = playDefaultSound;
        }
    }
}
