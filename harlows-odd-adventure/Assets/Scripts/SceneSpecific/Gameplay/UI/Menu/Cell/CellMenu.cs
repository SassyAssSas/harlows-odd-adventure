using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.Saves;
using Violoncello.Harlow.Global.UI;
using System;
using Zenject;
using TMPro;

namespace Violoncello.Harlow.Gameplay {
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

        [SerializeField]
        private TextMeshProUGUI _description;

        [SerializeField]
        private SoundConfig _saveSoundConfig;

        [SerializeField]
        private SoundConfig _loadSoundConfig;

        private InputService input;

        private ListButtonSelector[] navigationSubselectors;

        private SaveFile[] saveFiles;

        private ProjectModel _projectModel;
        private AudioPlayer _audioPlayer;
        private Textbox _textbox;
        private SaveManager _saveManager;
        private SettingsModel _settingsModel;
        private RoomManager _roomManager;

        [Inject]
        private void Construct(
            ProjectModel projectModel,
            SettingsModel settingsModel,
            AudioPlayer audioPlayer,
            Textbox textbox,
            SaveManager saveManager,
            RoomManager roomManager
        ) {
            _projectModel = projectModel;
            _audioPlayer = audioPlayer;
            _textbox = textbox;
            _saveManager = saveManager;
            _settingsModel = settingsModel;
            _roomManager = roomManager;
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

            _settingsButtonSelector.SetButtonsContent(_settingsModel.SettingsCount, (id, button)  => {
                ((LabelValueButton)button).SetTextAndValue(_settingsModel[id].Name, _settingsModel[id].GetValueString());
            });

            _saveSlotButtonSelector.SetButtonsContent(saveFiles.Length, (id, button) => {
                ((SaveSlotButton)button).Initialize(id + 1, saveFiles[id]);
            });

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedId = new HeapContainer<int>();

            var blockSelectionCondition = new Func<int, bool>((id) => {
                return id == 0 && !_roomManager.ActiveRoom.EnableSaving;
            });

            var onNavigationButtonSelectionSwitch = new Action<int, int>((previousId, currentId) => {
                navigationSubselectors[previousId].gameObject.SetActive(false);
                navigationSubselectors[previousId].Show();

                navigationSubselectors[currentId].gameObject.SetActive(true);
                navigationSubselectors[currentId].ShowPreview();
            });

            navigationSubselectors[navigationSelectedId.Value].gameObject.SetActive(true);
            navigationSubselectors[navigationSelectedId.Value].ShowPreview();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_navigationButtonSelector.SelectButtonRoutine(
                    navigationConfirmedSelection,
                    navigationSelectedId,
                    cancellationToken,
                    onNavigationButtonSelectionSwitch,
                    blockSelectionCondition,
                    keepButtonSelectedOnConfirm: true
                ));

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
                selector.Show();
                selector.gameObject.SetActive(false);
            }

            gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectSaveSlotRoutine(CancellationToken cancellationToken) {
            _saveSlotButtonSelector.Show();

            _saveActionButtonSelector.gameObject.SetActive(true);

            var defaultSelectedId = _projectModel.CurrentSaveFileID != -1
                ? _projectModel.CurrentSaveFileID
                : 0;

            var slotConfirmedSelection = new HeapContainer<bool>();
            var slotSelectedId = new HeapContainer<int>(defaultSelectedId);

            while (!cancellationToken.IsCancellationRequested) {
                _saveSlotButtonSelector.SetButtonsContent(saveFiles.Length, (id, button) => ((SaveSlotButton)button).Initialize(id + 1, saveFiles[id]));

                yield return Routine.WaitForSubroutine(_saveSlotButtonSelector.SelectButtonRoutine(slotConfirmedSelection, slotSelectedId, cancellationToken, keepButtonSelectedOnConfirm: true));

                if (!slotConfirmedSelection) {
                    break;
                }

                var actionConfirmedSelection = new HeapContainer<bool>();
                var actionSelectedId = new HeapContainer<int>();

                var actionBlockSelectionCondition = new Func<int, bool>((id) => {
                    if (id == 0) { // Save
                        return !_roomManager.ActiveRoom.EnableSaving;
                    }
                    else { // Load
                        return saveFiles[slotSelectedId.Value] == null; // Trying to load empty file
                    }
                }); 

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

            _saveSlotButtonSelector.ShowPreview();

            _saveActionButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> LoadSaveFile(int slotId, CancellationToken cancellationToken) {
            var customSounds = new Func<int, CustomSound>((id) => id == 0 ? new(_loadSoundConfig) : CustomSound.DefaultSound);

            var selectedId = new HeapContainer<int>();
            var question = new DialogueQuestion("* Unsaved progress will be lost.\n* Load the file?", 2, "Yes", "No");

            yield return Routine.WaitForSubroutine(DisplayQuestionRoutine(question, selectedId, cancellationToken, customSounds));

            if (selectedId == 0) {
                yield return Routine.WaitForAll(
                    Routine.Run(_cover.ShowRoutine(0.5f)),
                    Routine.Run(_audioPlayer.SoftStopBackgroundMusicRoutine())
                );

                _projectModel.CurrentSaveFileID = slotId;

                yield return Routine.WaitForSubroutine(_saveManager.InitializeSessionRoutine(slotId, true));

                if (!_audioPlayer.IsBackgroundMusicPlaying) {
                    _audioPlayer.SoftPlayBackgroundMusic();
                }

                yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.5f));
            }
        }

        private IEnumerator<Routine> WriteSaveFile(int slotId, CancellationToken cancellationToken) {
            var save = true;

            if (saveFiles[slotId] != null) {
                var customSounds = new Func<int, CustomSound>((id) => id == 0 ? new(_saveSoundConfig) : CustomSound.DefaultSound);

                var selectedId = new HeapContainer<int>();
                var question = new DialogueQuestion("* Save file will be overwritten.\n* Save in this slot?", 2, "Yes", "No");

                yield return Routine.WaitForSubroutine(DisplayQuestionRoutine(question, selectedId, cancellationToken, customSounds));

                save = selectedId == 0;
            }
            else {
                _audioPlayer.PlayOneShot(_saveSoundConfig.Name);
            }

            if (save) {
                var saveFile = _saveManager.CreateSaveFileFromCurrentSession();

                saveFiles[slotId] = saveFile;
                _projectModel.CurrentSaveFileID = slotId;
                
                yield return Routine.WaitForSubroutine(SaveService.CreateSaveFileRoutine(saveFile, slotId));
            }
        }

        private IEnumerator<Routine> DisplayQuestionRoutine(DialogueQuestion question, HeapContainer<int> selectedId, CancellationToken cancellationToken, Func<int, CustomSound> customSounds = null) {
            Hide();

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayQuestionRoutine(question, selectedId, cancellationToken, customSounds));

            _textbox.Hide();

            Show();
        }

        private IEnumerator<Routine> ConfigureSettingsRoutine(CancellationToken cancellationToken) {
            _settingsButtonSelector.Show();

            _description.gameObject.SetActive(true);
            _description.text = _settingsModel[0].Description;

            var onSelectionChanged = new Action<int, int>((previous, current) => {
                _description.text = _settingsModel[current].Description;
            });

            var settingConfirmedSelection = new HeapContainer<bool>();
            var settingSelectedId = new HeapContainer<int>();
            
            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_settingsButtonSelector.SelectButtonRoutine(
                    confirmedSelection: settingConfirmedSelection, 
                    selectedContentId: settingSelectedId, 
                    cancellationToken: cancellationToken, 
                    onButtonSwitch: onSelectionChanged
                ));

                if (!settingConfirmedSelection) {
                    break;
                }

                _settingsModel[settingSelectedId.Value].ToggleValue();
            }

            yield return Routine.WaitForSubroutine(_saveManager.UpdateSettingsFileFromCurrentSettingsRoutine());

            _description.gameObject.SetActive(false);

            _settingsButtonSelector.ShowPreview();
        }
    }
}
