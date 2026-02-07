using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Harlow.Global.Saves;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow {
    public class Bootstrap : MonoBehaviour {
        [SerializeField]
        private string _applicationWindowTitle;

        [SerializeField]
        private string _nextSceneName;

        private SettingsModel _settingsModel;

        [Inject]
        private void Construct(SettingsModel settingsModel) {
            _settingsModel = settingsModel;
        }

        private void Start() {
            Debug.developerConsoleVisible = true;
            Routine.Run(StartRoutine);
        }

        private IEnumerator<Routine> StartRoutine() {
            var settings = new HeapContainer<SettingsFile>();

            yield return Routine.WaitForSubroutine(SaveService.LoadSettingsFileRoutine(settings));

            ValidateSettingsFile(settings);

            InitializeSettingsModel(settings);

            SceneManager.LoadScene(_nextSceneName);
        }

        private void InitializeSettingsModel(SettingsFile settings) {
            _settingsModel.AutoRun.Value = settings.AutoRun;
            _settingsModel.MusicVolume.Value = settings.MusicVolume;
            _settingsModel.SfxVolume.Value = settings.SfxVolume;
            _settingsModel.VoiceVolume.Value = settings.VoiceVolume;
            _settingsModel.WindowScale.Value = settings.WindowScale;
            _settingsModel.TTSVoiceDubbing.Value = settings.TTSVoiceDubbing;
        }

        private void ValidateSettingsFile(SettingsFile settings) {
            settings.MusicVolume = Mathf.Clamp(settings.MusicVolume, 0, 100);
            settings.VoiceVolume = Mathf.Clamp(settings.VoiceVolume, 0, 100);
            settings.SfxVolume = Mathf.Clamp(settings.SfxVolume, 0, 100);

            var resolutionsAmount = Screen.currentResolution.height / 480;

            settings.WindowScale = Mathf.Clamp(settings.WindowScale, 1, resolutionsAmount + 1);

            settings.FpsMode = Mathf.Clamp(settings.FpsMode, 0, 2);
        }
    }
}
