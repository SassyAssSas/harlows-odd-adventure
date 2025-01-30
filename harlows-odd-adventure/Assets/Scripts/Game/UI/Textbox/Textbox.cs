using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class Textbox : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private TextboxText _textboxText;

        [SerializeField]
        private TextboxButtons _textboxButtons;

        public void Show() {
            gameObject.SetActive(true);
        }

        public void Hide() {
            gameObject.SetActive(false);
        }

        public IEnumerator<Routine> PlayDialogue(Dialogue dialogue, CancellationToken cancellationToken = default, bool adjustBackgroundMusicVolume = true) {
            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());
            }

            yield return new Routine(_textboxText.PlayDialogueRoutine(dialogue, cancellationToken));

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }
        }

        public IEnumerator<Routine> DisplayLineRoutine(DialogueLine line, bool awaitInput, CancellationToken cancellationToken = default, bool adjustBackgroundMusicVolume = true) {
            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());
            }
            yield return new Routine(_textboxText.DisplayDialogueLineRoutine(line, awaitInput, cancellationToken));

            if (adjustBackgroundMusicVolume) {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }
        }

        public IEnumerator<Routine> SelectButtonRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<Vector2Int> selectedId, PageMode pageMode, CancellationToken cancellationToken = default, params TextboxPage[] pages) {
            yield return new Routine(_textboxButtons.SelectButtonRoutine(confirmedSelection, selectedId, pageMode, cancellationToken, pages));
        }
    }
}