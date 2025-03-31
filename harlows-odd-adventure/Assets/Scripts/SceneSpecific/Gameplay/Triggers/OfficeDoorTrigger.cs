using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class OfficeDoorTrigger : Trigger {
        [SerializeField]
        private GameObject _officeDoor;

        [SerializeField]
        private SoundConfig _doorCloseSfx;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken = default) {
            if (!_officeDoor.activeInHierarchy) {
                _audioPlayer.PlayOneShot(_doorCloseSfx.Name);
                _officeDoor.SetActive(true);
            }

            yield break;
        }
    }
}
