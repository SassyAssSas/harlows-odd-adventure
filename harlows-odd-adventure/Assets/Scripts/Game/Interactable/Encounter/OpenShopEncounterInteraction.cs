using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class OpenShopEncounterInteraction : EncounterInteraction {
        [SerializeField]
        private SoundConfig _lightFlickerSfx;

        private SessionModel _sessionModel;
        private AudioPlayer _audioPlayer;
        private Cover _cover;

        [Inject]
        private void Construct(SessionModel sessionModel, AudioPlayer audioPlayer, Cover cover) {
            _sessionModel = sessionModel;
            _audioPlayer = audioPlayer;
            _cover = cover;
        }

        protected override IEnumerator<Routine> OnEncounterFinished(bool didWin, CancellationToken cancellationToken) {
            if (!didWin) {
                yield break;
            }

            yield return Routine.WaitForSeconds(0.2f);

            _cover.Show(0f);
            _audioPlayer.PlayOneShot(_lightFlickerSfx.Name);

            yield return Routine.WaitForSeconds(0.25f);

            _cover.Hide(0f);
            _audioPlayer.PlayOneShot(_lightFlickerSfx.Name);

            _sessionModel.KilledDiningRoomTrashcan = true;
        }
    }
}
