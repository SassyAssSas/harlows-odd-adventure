using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class DialogueInteraction : PixelPerfectMonobehaviour, IInteractable {
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private Dialogue _dialogue;

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            _audioPlayer.EaseSoundVolumeToDialogue("mus-location-main");
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_dialogue, cancellationToken));

            _audioPlayer.EaseSoundVolumeToDefault("mus-location-main");
            _textbox.Hide();
        }
    }
}
