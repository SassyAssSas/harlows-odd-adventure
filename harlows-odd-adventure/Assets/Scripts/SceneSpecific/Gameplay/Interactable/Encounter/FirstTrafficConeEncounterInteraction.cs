using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using Violoncello.Harlow.Gameplay.Encounters;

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

        protected override IEnumerator<Routine> OnEncounterFinished(EncounterResult result, CancellationToken cancellationToken) {
            if (result != EncounterResult.Victory) {
                yield break;
            }

            gameObject.SetActive(false);

            yield return Routine.WaitForSeconds(0.2f);

            _sessionModel.KilledStageTrafficCone = true;
        }
    }
}
