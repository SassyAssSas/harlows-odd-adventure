using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Gameplay.Encounters;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class StageTrafficConeEncounterInteraction : EncounterInteraction<StageTrafficConeEncounterInteraction> {
        [Header("Notification")]
        [SerializeField]
        private SoundConfig _notificationSound;

        [SerializeField]
        private string _notitifcationText;

        [SerializeField]
        private float _notitifcationDelaySeconds;
        
        [SerializeField]
        private bool _showNotification;

        private TextNotificationView _notificationView;
        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(TextNotificationView notificationView, AudioPlayer audioPlayer) {
            _notificationView = notificationView;
            _audioPlayer = audioPlayer;
        }

        protected override IEnumerator<Routine> OnEncounterFinished(EncounterResult result, CancellationToken cancellationToken) {
            if (result != EncounterResult.Victory) {
                yield break;
            }

            gameObject.SetActive(false);

            if (_showNotification) {
                Routine.Run(WaitAndShowNotificationRoutine(cancellationToken));
            }
        }

        private IEnumerator<Routine> WaitAndShowNotificationRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_notitifcationDelaySeconds, cancellationToken);

            Routine.Run(_notificationView.ShowRoutine(_notitifcationText, cancellationToken));
            _audioPlayer.PlayOneShot(_notificationSound.Name);
        }
    }
}
