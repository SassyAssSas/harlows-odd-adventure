using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using Violoncello.Harlow.Gameplay;
using Violoncello.Harlow.Global.Saves;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow {
    public class ContinueMenu : Menu {
        [SerializeField]
        private ListButtonSelector _saveSlotButtonSelector;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private float _introLoadingSleepTime;

        [SerializeField]
        private float _gameLoadingSleepTime;

        private SaveFile[] saveFiles;

        private ProjectModel _projectModel;
        private AudioPlayer _audioPlayer;

        public bool DidSelectSaveFile { get; private set; } // I know it's ass. EVERYTHING is ass here. I'm THAT short on time. I'm DESPERATE

        [Inject]
        private void Construct(AudioPlayer audioPlayer, ProjectModel projectModel) {
            _audioPlayer = audioPlayer;
            _projectModel = projectModel;
        }

        private void Awake() {
            saveFiles = SaveService.LoadSaveFiles();
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            var blockSelectionCondition = new Func<int, bool>((id) => saveFiles[id] == null);

            var confirmedSelection = new HeapContainer<bool>();
            var selectedId = new HeapContainer<int>();

            _saveSlotButtonSelector.SetButtonsContent(saveFiles.Length, (id, button) => {
                ((SaveSlotButton)button).Initialize(id + 1, saveFiles[id]);
            });

            yield return Routine.WaitForSubroutine(_saveSlotButtonSelector.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedId,
                cancellationToken: cancellationToken,
                keepButtonSelectedOnConfirm: true,
                hideMarkerAfterConfirm: false,
                blockSelectionCondition: blockSelectionCondition
            ));

            if (!confirmedSelection) {
                yield break;
            }

            _projectModel.CurrentSaveFileID = selectedId.Value;

            DidSelectSaveFile = true;

            yield return Routine.WaitForSubroutine(StartGameRoutine(cancellationToken));
        }

        private IEnumerator<Routine> StartGameRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(1f));

            var asyncOperation = SceneManager.LoadSceneAsync("persistent-gameplay", LoadSceneMode.Single);
            asyncOperation.allowSceneActivation = false;

            Routine.WaitForSubroutine(_audioPlayer.EaseBackgroundMusicVolumeToDeafOverTimeRoutine(_gameLoadingSleepTime));

            yield return Routine.WaitForSeconds(_gameLoadingSleepTime);

            asyncOperation.allowSceneActivation = true;
        }
    }
}
