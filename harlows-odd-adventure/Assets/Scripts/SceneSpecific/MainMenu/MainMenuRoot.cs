using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;
using Violoncello.Harlow.Global.Saves;

namespace Violoncello.Harlow.MM {
    public class MainMenuRoot : MonoBehaviour {
        [SerializeField]
        private SoundConfig _menuTheme;

        [SerializeField]
        private MainMenu _mainMenu;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Stars _stars;

        [Header("Delays")]
        [SerializeField, Min(0f)]
        private float _hideCoverDelaySeconds = 0.1f;

        [SerializeField, Min(0f)]
        private float _hideCoverTimeSeconds = 0.65f;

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
            yield return Routine.WaitForSubroutine(InitializeStarsRoutine);

            yield return Routine.WaitForSeconds(_hideCoverDelaySeconds);

            _cover.Hide(_hideCoverTimeSeconds);

            _audioPlayer.SetBackgroundMusic(_menuTheme.Name);
            _audioPlayer.SoftPlayBackgroundMusic();

            Routine.Run(_mainMenu.BrowseRoutine(cts.Token));
        }

        private IEnumerator<Routine> InitializeStarsRoutine() {
            var container = new HeapContainer<AchievementsFile>();

            yield return Routine.WaitForSubroutine(SaveService.LoadAchievementsFileRoutine(container));

            _stars.SetAmount(container.Value.Count());
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }
    }
}
