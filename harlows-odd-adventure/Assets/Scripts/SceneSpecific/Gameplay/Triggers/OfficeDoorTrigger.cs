using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Collider2D))]
    public class OfficeDoorTrigger : Trigger {
        [SerializeField, GetComponent]
        private new Collider2D collider;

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

        public void TryPerform() {
            if (!_officeDoor.activeInHierarchy) {
                var filter = new ContactFilter2D() {
                    useLayerMask = true,
                    layerMask = Layers.PlayerLayerMask
                };

                var results = new List<Collider2D>();

                if (collider.Overlap(filter, results) > 0) {
                    _audioPlayer.PlayOneShot(_doorCloseSfx.Name);
                    _officeDoor.SetActive(true);
                }
            }
        }
    }
}
