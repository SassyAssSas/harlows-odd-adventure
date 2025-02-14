using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Bluename.Saves;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class SaveMenu : Menu {
        [SerializeField]
        private ListButtonSelector _navigationButtonSelector;

        [SerializeField]
        private ListButtonSelector _slotButtonSelector;

        private InputService input;

        private SaveFile[] saveFiles;

        private void Awake() {
            input = new();
            input.Enable();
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

            _slotButtonSelector.SetButtonsContent(saveFiles.Length, (id, button) => ((SaveSlotButton)button).Initialize(id + 1, saveFiles[id]));

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_navigationButtonSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedId, cancellationToken));

                if (!navigationConfirmedSelection) {
                    break;
                }
                
                yield return navigationSelectedId.Value switch {
                    0 => Routine.WaitForSubroutine(SaveRoutine(cancellationToken)),
                    1 => Routine.WaitForSubroutine(LoadRoutine(cancellationToken)),
                    _ => throw new System.NotImplementedException($"Unhandled button id: {navigationSelectedId.Value}"),
                };

                yield return Routine.NextFrame();
            }

            gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SaveRoutine(CancellationToken cancellationToken) {
            var slotConfirmedSelection = new HeapContainer<bool>();
            var slotSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_slotButtonSelector.SelectButtonRoutine(slotConfirmedSelection, slotSelectedId, cancellationToken));

                if (!slotConfirmedSelection) {
                    break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> LoadRoutine(CancellationToken cancellationToken) {
            var blockSelectionCondition = new Func<int, bool>((id) => saveFiles[id] == null);

            var slotConfirmedSelection = new HeapContainer<bool>();
            var slotSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_slotButtonSelector.SelectButtonRoutine(slotConfirmedSelection, slotSelectedId, cancellationToken, blockSelectionCondition: blockSelectionCondition));

                if (!slotConfirmedSelection) {
                    break;
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
