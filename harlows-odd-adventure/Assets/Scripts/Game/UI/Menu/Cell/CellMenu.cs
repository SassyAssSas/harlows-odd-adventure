using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Bluename.Saves;
using System;
using Zenject;
using UnityEngine.SceneManagement;

namespace Violoncello.Bluename {
    public class CellMenu : Menu {
        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private ListButtonSelector _navigationButtonSelector;

        [SerializeField]
        private ListButtonSelector _saveSlotButtonSelector;

        [SerializeField]
        private ListButtonSelector _saveActionButtonSelector;

        [SerializeField]
        private ListButtonSelector _settingsButtonSelector;

        private InputService input;

        private ListButtonSelector[] navigationSubselectors;

        private SaveFile[] saveFiles;
        private SettingsFile settings;

        private Player _player;
        private ProjectModel _projectModel;
        private AudioPlayer _audioPlayer;
        private Textbox _textbox;
        private SaveManager _saveManager;
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(Player player, ProjectModel projectModel, SessionModel sessionModel, AudioPlayer audioPlayer, Textbox textbox, SaveManager saveManager) {
            _player = player;
            _projectModel = projectModel;
            _audioPlayer = audioPlayer;
            _textbox = textbox;
            _saveManager = saveManager;
            _sessionModel = sessionModel;
        }

        private void Awake() {
            input = new();
            input.Enable();

            navigationSubselectors = new ListButtonSelector[] {
                _saveSlotButtonSelector,
                _settingsButtonSelector
            };
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            gameObject.SetActive(true);

            saveFiles = SaveService.LoadSaveFiles();
            settings = SaveService.LoadSettingsFile();

            _settingsButtonSelector.SetButtonsContent(4, (id, button) => { // ugly ass mfer
                switch (id) {
                    case 0:
                        ((SettingsToggleButton)button).Value = settings.AutoRun;
                        break;
                    case 1:
                        ((SettingsPercentageButton)button).Value = settings.MusicVolume;
                        break;
                    case 2:
                        ((SettingsPercentageButton)button).Value = settings.SoundVolume;
                        break;
                    case 3:
                        ((SettingsPercentageButton)button).Value = settings.VoiceVolume;
                        break;
                }
            });

            _saveSlotButtonSelector.SetButtonsContent(saveFiles.Length, (id, button) => ((SaveSlotButton)button).Initialize(id + 1, saveFiles[id]));

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedId = new HeapContainer<int>();

            var onNavigationButtonSelectionSwitch = new Action<int, int>((previousId, currentId) => {
                navigationSubselectors[previousId].gameObject.SetActive(false);
                navigationSubselectors[previousId].DisablePreview();

                navigationSubselectors[currentId].gameObject.SetActive(true);
                navigationSubselectors[currentId].EnablePreview();
            });

            navigationSubselectors[navigationSelectedId.Value].gameObject.SetActive(true);
            navigationSubselectors[navigationSelectedId.Value].EnablePreview();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_navigationButtonSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedId, cancellationToken, onNavigationButtonSelectionSwitch));

                if (!navigationConfirmedSelection) {
                    break;
                }

                yield return navigationSelectedId.Value switch {
                    0 => Routine.WaitForSubroutine(SelectSaveSlotRoutine(cancellationToken)),
                    1 => Routine.WaitForSubroutine(ConfigureSettingsRoutine(cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled button id: {navigationSelectedId.Value}"),
                };

                yield return Routine.NextFrame();
            }

            foreach (var selector in navigationSubselectors) {
                selector.DisablePreview();
                selector.gameObject.SetActive(false);
            }

            gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectSaveSlotRoutine(CancellationToken cancellationToken) {
            _saveSlotButtonSelector.DisablePreview();

            _saveActionButtonSelector.gameObject.SetActive(true);

            var defaultSelectedId = _projectModel.CurrentSaveFileID != -1
                ? _projectModel.CurrentSaveFileID
                : 0;

            var slotConfirmedSelection = new HeapContainer<bool>();
            var slotSelectedId = new HeapContainer<int>(defaultSelectedId);

            while (!cancellationToken.IsCancellationRequested) {
                _saveSlotButtonSelector.SetButtonsContent(saveFiles.Length, (id, button) => ((SaveSlotButton)button).Initialize(id + 1, saveFiles[id]));

                yield return Routine.WaitForSubroutine(_saveSlotButtonSelector.SelectButtonRoutine(slotConfirmedSelection, slotSelectedId, cancellationToken));

                if (!slotConfirmedSelection) {
                    break;
                }

                var actionConfirmedSelection = new HeapContainer<bool>();
                var actionSelectedId = new HeapContainer<int>();

                var actionBlockSelectionCondition = new Func<int, bool>((id) => id == 1 && saveFiles[slotSelectedId.Value] == null); // Trying to load empty file

                yield return Routine.WaitForSubroutine(_saveActionButtonSelector.SelectButtonRoutine(actionConfirmedSelection, actionSelectedId, cancellationToken, blockSelectionCondition: actionBlockSelectionCondition));

                if (!actionConfirmedSelection) {
                    continue;
                }

                yield return actionSelectedId.Value switch {
                    0 => Routine.WaitForSubroutine(WriteSaveFile(slotSelectedId.Value, cancellationToken)),
                    1 => Routine.WaitForSubroutine(LoadSaveFile(slotSelectedId.Value, cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled selection value: {actionSelectedId.Value}"),
                };

                yield return Routine.NextFrame();
            }

            _saveSlotButtonSelector.EnablePreview();

            _saveActionButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> LoadSaveFile(int slotId, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<int>();
            var question = new DialogueQuestion("* Unsaved progress will be lost.\n  Load the file?", "Yes", "No");

            yield return Routine.WaitForSubroutine(DisplayQuestionRoutine(question, selectedId, cancellationToken));

            if (selectedId == 0) {
                yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));

                _projectModel.CurrentSaveFileID = slotId;

                yield return Routine.WaitForSubroutine(_saveManager.InitializeSessionRoutine(slotId));

                yield return Routine.WaitForSecondsRealtime(0.5f);

                _audioPlayer.SoftPlayBackgroundMusic();

                yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.5f));
            }
        }

        private IEnumerator<Routine> WriteSaveFile(int slotId, CancellationToken cancellationToken) {
            var save = true;

            if (saveFiles[slotId] != null) {
                var selectedId = new HeapContainer<int>();
                var question = new DialogueQuestion("* Save file will be overwritten.\n  Save in this slot?", "Yes", "No");

                yield return Routine.WaitForSubroutine(DisplayQuestionRoutine(question, selectedId, cancellationToken));

                save = selectedId == 0;
            }

            if (save) {
                var saveFile = _saveManager.CreateSessionSaveFile();

                saveFiles[slotId] = saveFile;

                yield return Routine.WaitForSubroutine(SaveService.CreateSaveFileRoutine(saveFile, slotId));
            }
        }

        private IEnumerator<Routine> DisplayQuestionRoutine(DialogueQuestion question, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            Hide();

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayQuestionRoutine(question, selectedId, cancellationToken));

            _textbox.Hide();

            Show();
        }

        private IEnumerator<Routine> ConfigureSettingsRoutine(CancellationToken cancellationToken) {
            _settingsButtonSelector.DisablePreview();

            var settingConfirmedSelection = new HeapContainer<bool>();
            var settingSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_settingsButtonSelector.SelectButtonRoutine(settingConfirmedSelection, settingSelectedId, cancellationToken));

                if (!settingConfirmedSelection) {
                    break;
                }

                switch (settingSelectedId.Value) {
                    case 0:
                        settings.AutoRun = !settings.AutoRun;
                        _player.AutoRun = settings.AutoRun;
                        break;

                    case 1:
                        settings.MusicVolume = GetNextVolumeValue(settings.MusicVolume);
                        _audioPlayer.SetSoundTypeVolume(SoundType.Music, (float)settings.MusicVolume / 100);
                        break;

                    case 2:
                        settings.SoundVolume = GetNextVolumeValue(settings.SoundVolume);
                        _audioPlayer.SetSoundTypeVolume(SoundType.SFX, (float)settings.SoundVolume / 100);
                        break;

                    case 3:
                        settings.VoiceVolume = GetNextVolumeValue(settings.VoiceVolume);
                        _audioPlayer.SetSoundTypeVolume(SoundType.Voice, (float)settings.VoiceVolume / 100);
                        break;

                    default:
                        throw new NotImplementedException($"Unhandled selection case: {settingSelectedId.Value}");
                }
            }

            yield return Routine.WaitForSubroutine(SaveService.SaveSettingsRoutine(settings));

            _settingsButtonSelector.EnablePreview();
        }

        private int GetNextVolumeValue(int current) {
            return current <= 9 ? 100 : current - 10;
        }
    }
}
