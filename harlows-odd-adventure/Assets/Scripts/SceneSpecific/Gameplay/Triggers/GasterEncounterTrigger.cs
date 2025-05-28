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
        private Encounter _encounter;

        private EncounterStarter _encounterStarter;
        private Cover _cover;
        private AudioPlayer _audioPlayer;
        private Textbox _textbox;

        [Inject]
        private void Construct(EncounterStarter encounterStarter, Cover cover, AudioPlayer audioPlayer, Textbox textbox) {
            _encounterStarter = encounterStarter;
            _cover = cover;
            _audioPlayer = audioPlayer;
            _textbox = textbox;
        }

        protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDeafOverTimeRoutine(0.5f)),
                Routine.Run(_cover.ShowRoutine(0.5f))
            );

            yield return Routine.WaitForSeconds(1f);

            yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_preEncounterDialogue, cancellationToken));

            yield return Routine.WaitForSeconds(1f);

            yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_heComesDialogue, cancellationToken));

            var result = new HeapContainer<EncounterResult>();

            yield return Routine.WaitForSubroutine(_encounterStarter.ForceStartEncounterRoutine(
                encounter: _encounter,
                result: result,
                cancellationToken: cancellationToken,
                harlowInTheMiddle: true, 
                canFlee: false,
                hideCoverAfterwards: false,
                resumeBackgroundMusicAfterwards: false
            ));

            if (result != EncounterResult.Victory) {
                yield break;
            }

            yield return Routine.WaitForSeconds(1f);

            yield return Routine.WaitForSubroutine(ShowDialogueRoutine(_postEncounterDialogue, cancellationToken));

            var asyncOperation = SceneManager.LoadSceneAsync("credits");
            asyncOperation.allowSceneActivation = false;

            yield return Routine.WaitForSeconds(2f);

            asyncOperation.allowSceneActivation = true;

            yield return Routine.WaitForAsyncOperation(asyncOperation);
        }

        private IEnumerator<Routine> ShowDialogueRoutine(Dialogue dialogue, CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(dialogue, cancellationToken, false));

            _textbox.Hide();
        }
    }
}
