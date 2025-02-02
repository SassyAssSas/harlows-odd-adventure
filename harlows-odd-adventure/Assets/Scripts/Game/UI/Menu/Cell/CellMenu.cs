using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Bluename.Saves;
using System;
using Zenject;

namespace Violoncello.Bluename {
    public class CellMenu : Menu {
        [Inject]
        private AudioPlayer _audioPlayer;

        [Inject]
        private Textbox _textbox;

        [SerializeField]
        private DialogueLine _unsavedProgress;

        [SerializeField]
        private Player _player;

        [SerializeField]
        private ButtonSelector _navigationButtonSelector;

        [SerializeField]
        private ButtonSelector _saveSlotButtonSelector;

        [SerializeField]
        private ButtonSelector _saveActionButtonSelector;

        [SerializeField]
        private ButtonSelector _settingsButtonSelector;

        private InputService input;

        private ButtonSelector[] navigationSubselectors;

        private SaveData[] saveFiles;
        private SettingsSaveData settings;

        private void Awake() {
            input = new();
            input.Enable();

            navigationSubselectors = new ButtonSelector[] {
                _saveSlotButtonSelector,
                _settingsButtonSelector
            };
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            gameObject.SetActive(true);

            saveFiles = SaveService.LoadSaveFiles();
            settings = SaveService.LoadSettings();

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

            var slotConfirmedSelection = new HeapContainer<bool>();
            var slotSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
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
                    0 => Routine.WaitForSubroutine(WriteSaveFile(cancellationToken)),
                    1 => Routine.WaitForSubroutine(LoadSaveFile(cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled selection value: {actionSelectedId.Value}"),
                };

                yield return Routine.NextFrame();
            }

            _saveSlotButtonSelector.EnablePreview();

            _saveActionButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> LoadSaveFile(CancellationToken cancellationToken) {
            var answer = new HeapContainer<bool>();

            yield return Routine.WaitForSubroutine(DisplayQuestionRoutine("* All the unsaved progress will\n  be lost. Load the file?", answer, cancellationToken));
        }

        private IEnumerator<Routine> WriteSaveFile(CancellationToken cancellationToken) {
            yield return Routine.NextFrame();
        }

        private IEnumerator<Routine> DisplayQuestionRoutine(string text, HeapContainer<bool> answer, CancellationToken cancellationToken) {
            Hide();

            _textbox.Show();

            var line = new DialogueLine(text, 40);

            Routine.Run(_textbox.DisplayLineRoutine(line, false, cancellationToken, false));

            var confirmedSelection = new HeapContainer<bool>();
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(bl: "No", br: "Yes");

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmedSelection, selectedId, PageMode.Horizontal, cancellationToken, page));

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
