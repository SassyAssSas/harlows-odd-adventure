using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Bluename.Saves;
using Violoncello.Routines;
using Violoncello.Services;
using Zenject;

namespace Violoncello.Bluename {
    public class MainMenu : Menu {
        [SerializeField]
        private ButtonSelector _navigationButtonsSelector;

        private AudioPlayer _audioPlayer;

        private TextBehaviourPair[] NoSavesNavigationButtonsContent;
        private TextBehaviourPair[] HasSavesNavigationButtonsContent;

        [SerializeField]
        private Cover _cover;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            NoSavesNavigationButtonsContent = new TextBehaviourPair[] {
                new("New Game", OnPlayButtonPressed),
                new("Credits", OnCreditsButtonPressed),
                new("Exit", OnExitButtonPressed)
            };

            HasSavesNavigationButtonsContent = new TextBehaviourPair[] {
                new("New Game", OnPlayButtonPressed),
                new("Continue", OnContinueButtonPressed),
                new("Credits", OnCreditsButtonPressed),
                new("Exit", OnExitButtonPressed)
            };
        }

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

                var finishExecution = new HeapContainer<bool>();

                yield return Routine.WaitForSubroutine(buttonsContent[navigationSelectedId.Value].Behaviour.Invoke(cancellationToken, finishExecution));

                if (finishExecution) {
                    break;
                }
            }
        }

        private IEnumerator<Routine> OnPlayButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(1f));

            Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDeafRoutine());

            SceneManager.LoadScene("persistent-gameplay", LoadSceneMode.Single);

            finishExecution.Value = true;
        }

        private IEnumerator<Routine> OnContinueButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            yield break;
        }

        private IEnumerator<Routine> OnCreditsButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            yield break;
        }

        private IEnumerator<Routine> OnExitButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
#if UNITY_EDITOR
            Debug.Log("Quitting the appliaction.");
#endif
            Application.Quit();

            yield break;
        }

        private class TextBehaviourPair {
            public string Text { get; set; }
            public Func<CancellationToken, HeapContainer<bool>, IEnumerator<Routine>> Behaviour { get; set; }

            public TextBehaviourPair(string text, Func<CancellationToken, HeapContainer<bool>,IEnumerator<Routine>> behaviour) {
                Text = text;
                Behaviour = behaviour;
            }
        }
    }
}
