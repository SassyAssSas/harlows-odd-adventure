using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Harlow.Global.UI;
using Violoncello.Harlow.Global.Saves;
using Violoncello.Routines;
using Zenject;
using Violoncello.Extensions;

namespace Violoncello.Harlow.MM {
    public class MainMenu : Menu {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;
        
        [SerializeField]
        private ScrollCredits _scrollCredits;

        [SerializeField]
        private GameObject _intro;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private float _introLoadingSleepTime;

        [SerializeField]
        private float _gameLoadingSleepTime;

        [SerializeField]
        private ListButtonSelector _navigationButtonsSelector;

        [SerializeField]
        private SettingsMenu _settingsMenu;

        [SerializeField]
        private ContinueMenu _continueMenu;
        
        private AudioPlayer _audioPlayer;
        private ProjectModel _projectModel;

        private TextBehaviourPair[] NoSavesNavigationButtonsContent;
        private TextBehaviourPair[] HasSavesNavigationButtonsContent;

        private InputService input;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, ProjectModel projectModel) {
            _audioPlayer = audioPlayer;
            _projectModel = projectModel;
        }

        private void Awake() {
            input = new();

            NoSavesNavigationButtonsContent = new TextBehaviourPair[] {
                new("New Game", OnNewGameButtonPressed),
                new("Settings", OnSettingsButtonPressed),
                new("Credits", OnCreditsButtonPressed),
                new("Exit", OnExitButtonPressed)
            };

            HasSavesNavigationButtonsContent = new TextBehaviourPair[] {
                new("Continue", OnContinueButtonPressed),
                new("New Game", OnNewGameButtonPressed),
                new("Settings", OnSettingsButtonPressed),
                new("Credits", OnCreditsButtonPressed),
                new("Exit", OnExitButtonPressed)
            };
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            var hasSaveFiles = SaveService.AnySaveFiles();

            var buttonsContent = hasSaveFiles
                ? HasSavesNavigationButtonsContent
                : NoSavesNavigationButtonsContent;

            var verticalPosition = hasSaveFiles
                ? 0
                : -32;

            _rectTransform.anchoredPosition = _rectTransform.anchoredPosition.But(y: verticalPosition);

            _navigationButtonsSelector.SetButtonsContent(buttonsContent.Length, (id, button) => ((TextButton)button).Text = buttonsContent[id].Text);

            var navigationConfirmedSelection = new HeapContainer<bool>();
            var navigationSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_navigationButtonsSelector.SelectButtonRoutine(navigationConfirmedSelection, navigationSelectedId, cancellationToken, canBeCancelled: false, hideMarkerAfterConfirm: false));

                var finishExecution = new HeapContainer<bool>();

                yield return Routine.WaitForSubroutine(buttonsContent[navigationSelectedId.Value].Behaviour.Invoke(cancellationToken, finishExecution));

                if (finishExecution) {
                    break;
                }
            }
        }

        private IEnumerator<Routine> OnNewGameButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            _projectModel.CurrentSaveFileID = -1;

            finishExecution.Value = true;

            yield return Routine.WaitForSubroutine(StartGameRoutine(cancellationToken));
        }

        private IEnumerator<Routine> OnContinueButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            Hide();
            _continueMenu.Show();

            yield return Routine.WaitForSubroutine(_continueMenu.BrowseRoutine(cancellationToken, this));

            finishExecution.Value = _continueMenu.DidSelectSaveFile;

            if (!finishExecution) {
                _continueMenu.Hide();
                Show();
            }
        }

        private IEnumerator<Routine> OnSettingsButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            Hide();
            _settingsMenu.Show();

            yield return Routine.WaitForSubroutine(_settingsMenu.BrowseRoutine(cancellationToken, this));

            _settingsMenu.Hide();
            Show();
        }

        private IEnumerator<Routine> OnCreditsButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            yield return Routine.WaitForSubroutine(_scrollCredits.PerformRoutine(cancellationToken));
        }

        private IEnumerator<Routine> OnExitButtonPressed(CancellationToken cancellationToken, HeapContainer<bool> finishExecution) {
            Debug.Log("Quitting the appliaction.");

            Application.Quit();

            yield break;
        }

        private IEnumerator<Routine> StartGameRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(1f));

            Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDeafRoutine());

            var asyncOperation = SceneManager.LoadSceneAsync("persistent-gameplay", LoadSceneMode.Single);
            asyncOperation.allowSceneActivation = false;

            _intro.SetActive(true);

            yield return Routine.WaitForSeconds(_introLoadingSleepTime);

            yield return Routine.WaitForSubroutine(_cover.HideRoutine(1f));

            input.Enable();

            yield return Routine.WaitUntil(() => input.Player.Z.inProgress);

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(1f));

            yield return Routine.WaitForSeconds(_gameLoadingSleepTime);

            asyncOperation.allowSceneActivation = true;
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
