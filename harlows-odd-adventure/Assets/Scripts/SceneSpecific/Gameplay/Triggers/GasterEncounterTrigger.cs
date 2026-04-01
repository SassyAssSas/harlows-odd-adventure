using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class GasterEncounterTrigger : Trigger {
        [SerializeField]
        private Dialogue _preEncounterDialogue;

        [SerializeField]
        private Dialogue _heComesDialogue;

        [SerializeField]
        private Dialogue _postEncounterDialogue;

        [SerializeField]
        private EncounterStrategy _encounter;

        [Header("Delays")]
        [SerializeField, Min(0f)]
        private float _preEncounterDialogueDelaySeconds = 1f;

        [SerializeField, Min(0f)]
        private float _heComesDialogueDelaySeconds = 1f;

        [SerializeField, Min(0f)]
        private float _postEncounterDialogueDelaySeconds = 1f;

        [SerializeField, Min(0f)]
        private float _loadCreditsDelaySeconds = 2f;

        private EncounterStarter _encounterStarter;
        private Cover _cover;
        private AudioPlayer _audioPlayer;
        private Textbox _textbox;
        private SaveManager _saveManager;

        [Inject]
        private void Construct(
            EncounterStarter encounterStarter,
            Cover cover,
            AudioPlayer audioPlayer,
            Textbox textbox,
            SaveManager saveManager
        ) {
            _encounterStarter = encounterStarter;
            _cover = cover;
            _audioPlayer = audioPlayer;
            _textbox = textbox;
            _saveManager = saveManager;
        }

        protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDeafOverTimeRoutine(0.5f)),
                Routine.Run(_cover.ShowRoutine(0.5f))
            );

            yield return Routine.WaitForSeconds(_preEncounterDialogueDelaySeconds);

            yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_preEncounterDialogue, cancellationToken));

            yield return Routine.WaitForSeconds(_heComesDialogueDelaySeconds);

            yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_heComesDialogue, cancellationToken));

            var result = new HeapContainer<EncounterResult>();

            yield return Routine.WaitForSubroutine(_encounterStarter.ForceStartEncounterRoutine(
                encounter: _encounter,
                result: result,
                cancellationToken: cancellationToken,
                harlowInTheMiddle: true, 
                canFlee: false,
                hideCoverAfterwards: false,
                resumeBackgroundMusicAfterVictory: false
            ));

            if (result == EncounterResult.Victory) {
                yield return Routine.WaitForSeconds(_postEncounterDialogueDelaySeconds);

                yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_postEncounterDialogue, cancellationToken));

                yield return Routine.WaitForSubroutine(_saveManager.AddCompletedMainStoryAchievement());

                var asyncOperation = SceneManager.LoadSceneAsync("credits");
                asyncOperation.allowSceneActivation = false;

                yield return Routine.WaitForSeconds(_loadCreditsDelaySeconds);

                asyncOperation.allowSceneActivation = true;

                yield return Routine.WaitForAsyncOperation(asyncOperation);
            }
            else {
                _cover.Hide(0.5f);

                _audioPlayer.SetBackgroundMusicVolume(0f);

                yield return Routine.NextFrame();

                _audioPlayer.PlayOrResumeBackgroundMusic();
                
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }
        }

        private IEnumerator<Routine> ShowDialogueRoutine(Dialogue dialogue, CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(dialogue, false, cancellationToken));

            _textbox.Hide();
        }
    }
}
