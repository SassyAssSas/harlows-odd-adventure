using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class FirstTrafficConeEncounterInteraction : EncounterInteraction {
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

            gameObject.SetActive(false);

            yield return Routine.WaitForSeconds(0.2f);

            _sessionModel.KilledStageTrafficCone = true;
        }
    }
}
