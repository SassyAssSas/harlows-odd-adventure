using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Bluename.Saves;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class MainMenu : Menu {
        [SerializeField]
        private ButtonSelector _navigationButtonsSelector;

        private static readonly TextBehaviourPair[] NoSavesNavigationButtonsContent = new TextBehaviourPair[] {
            new("New Game", OnPlayButtonPressed),
            new("Credits", OnCreditsButtonPressed),
            new("Exit", OnExitButtonPressed)
        };

        private static readonly TextBehaviourPair[] HasSavesNavigationButtonsContent = new TextBehaviourPair[] {
            new("New Game", OnPlayButtonPressed),
            new("Continue", OnContinueButtonPressed),
            new("Credits", OnCreditsButtonPressed),
            new("Exit", OnExitButtonPressed)
        };

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            var hasSaveFiles = SaveService.AnySaveFiles();

            var buttonsContent = hasSaveFiles
                ? HasSavesNavigationButtonsContent
                : NoSavesNavigationButtonsContent;

            _navigationButtonsSelector.SetButtonsContent(buttonsContent.Length, (id, button) => ((TextButton)button).Text = buttonsContent[id].Text);

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_navigationButtonsSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedId, cancellationToken, canBeCancelled: false));

                buttonsContent[navigationSelectedId.Value].Behaviour.Invoke();
            }
        }

        private static void OnPlayButtonPressed() {
            
        }

        private static void OnContinueButtonPressed() {
            
        }

        private static void OnCreditsButtonPressed() {
            
        }

        private static void OnExitButtonPressed() {
#if UNITY_EDITOR
            Debug.Log("Quitting the appliaction.");
#endif
            Application.Quit();
        }

        private class TextBehaviourPair {
            public string Text { get; set; }
            public Action Behaviour { get; set; }

            public TextBehaviourPair(string text, Action behaviour) {
                Text = text;
                Behaviour = behaviour;
            }
        }
    }
}
