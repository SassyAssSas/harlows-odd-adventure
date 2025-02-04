using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class MainMenuRoot : MonoBehaviour {
        [SerializeField]
        private SoundConfig _menuTheme;

        [SerializeField]
        private MainMenu _mainMenu;

        private CancellationTokenSource cts;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            cts = new();
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }

        private void Start() {
            _audioPlayer.SetBackgroundMusic(_menuTheme.Name);
            _audioPlayer.SoftPlayBackgroundMusic();

            Routine.Run(_mainMenu.BrowseRoutine(cts.Token));
        }
    }
}
