namespace Violoncello.Harlow {
    public class SettingsModel {
        private Setting[] settings;
        public Setting this[int id] => settings[id];

        public int SettingsCount => settings.Length;

        public BooleanSetting AutoRun { get; private set; }

        public VolumeSetting MusicVolume { get; private set; }
        public VolumeSetting SfxVolume { get; private set; }
        public VolumeSetting VoiceVolume { get; private set; }
        public BooleanSetting TTSVoiceDubbing { get; private set; }

        public BooleanSetting Fullscreen { get; private set; }
        public WindowScaleSetting WindowScale { get; private set; }

        public SettingsModel(
            BooleanSetting autoRunSetting,
            VolumeSetting musicVolumeSetting,
            VolumeSetting sfxVolumeSetting,
            VolumeSetting voiceVolumeSetting,
            BooleanSetting ttsVoiceDubbing,
            BooleanSetting fullscreenSetting,
            WindowScaleSetting windowScaleSetting
        ) {
            settings = new Setting[] {
                AutoRun = autoRunSetting,
                MusicVolume = musicVolumeSetting,
                SfxVolume = sfxVolumeSetting,
                VoiceVolume = voiceVolumeSetting,
                TTSVoiceDubbing = ttsVoiceDubbing,
                Fullscreen = fullscreenSetting,
                WindowScale = windowScaleSetting
            };
        }
    }
}
