using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow {
    public class SettingsModelInstaller : MonoInstaller {
        [SerializeField]
        private BooleanSetting _autoRunSetting;

        [SerializeField]
        private VolumeSetting _musicVolumeSetting;

        [SerializeField]
        private VolumeSetting _sfxVolumeSetting;

        [SerializeField]
        private VolumeSetting _voiceVolumeSetting;

        [SerializeField]
        private BooleanSetting _ttsVoiceDubbing;

        [SerializeField]
        private BooleanSetting _fullScreenSetting;

        [SerializeField]
        private WindowScaleSetting _windowScaleSetting;

        public override void InstallBindings() {
            ValidateSerializedFields();

            var settingsModel = new SettingsModel(
                _autoRunSetting,
                _musicVolumeSetting,
                _sfxVolumeSetting,
                _voiceVolumeSetting,
                _ttsVoiceDubbing,
                _fullScreenSetting,
                _windowScaleSetting
            );

            Container.BindInterfacesAndSelfTo<SettingsModel>()
                     .FromInstance(settingsModel)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_autoRunSetting, $"{nameof(_autoRunSetting)} is null.");
            Assert.IsNotNull(_musicVolumeSetting, $"{nameof(_musicVolumeSetting)} is null.");
            Assert.IsNotNull(_sfxVolumeSetting, $"{nameof(_sfxVolumeSetting)} is null.");
            Assert.IsNotNull(_voiceVolumeSetting, $"{nameof(_voiceVolumeSetting)} is null.");
            Assert.IsNotNull(_ttsVoiceDubbing, $"{nameof(_ttsVoiceDubbing)} is null.");
            Assert.IsNotNull(_fullScreenSetting, $"{nameof(_fullScreenSetting)} is null.");
            Assert.IsNotNull(_windowScaleSetting, $"{nameof(_windowScaleSetting)} is null.");
        }
    }
}
