using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow {
    public class MainMenuRoot : MonoBehaviour {
        [SerializeField]
        private SoundConfig _menuTheme;

        [SerializeField]
        private MainMenu _mainMenu;

        [SerializeField]
        private Cover _cover;

        private CancellationTokenSource cts;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            cts = new();
        }
        
        private void Start() {
            Routine.Run(StartRoutine);
        }

        private IEnumerator<Routine> StartRoutine() {
            yield return Routine.WaitForSeconds(0.1f);

            _cover.Hide(0.65f);

            _audioPlayer.SetBackgroundMusic(_menuTheme.Name);
            _audioPlayer.SoftPlayBackgroundMusic();

            Routine.Run(_mainMenu.BrowseRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }
    }
}
