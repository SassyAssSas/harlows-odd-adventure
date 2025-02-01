using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using Violoncello.Routines;
using Violoncello.Bluename.Saves;
using System;
using Zenject;

namespace Violoncello.Bluename {
    public class CellMenu : Menu {
        [Inject]
        private Textbox _textbox;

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

            yield return Routine.WaitForSubroutine(DisplayQuestionRoutine("* All the unsaved progress\n  will be lost. Continue?", answer, cancellationToken));
        }

        private IEnumerator<Routine> WriteSaveFile(CancellationToken cancellationToken) {
            yield return Routine.NextFrame();
        }

        private IEnumerator<Routine> DisplayQuestionRoutine(string text, HeapContainer<bool> answer, CancellationToken cancellationToken) {
            ParentMenu.Hide();
            Hide();

            _textbox.Show();

            var line = new DialogueLine(text, 40);

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, true, cancellationToken, false));

            _textbox.Hide();

            ParentMenu.Show();
            Show();
        }

        private IEnumerator<Routine> ConfigureSettingsRoutine(CancellationToken cancellationToken) {
            var slotConfirmedSelection = new HeapContainer<bool>();
            var slotSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_saveSlotButtonSelector.SelectButtonRoutine(slotConfirmedSelection, slotSelectedId, cancellationToken));

                if (!slotConfirmedSelection) {
                    break;
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
