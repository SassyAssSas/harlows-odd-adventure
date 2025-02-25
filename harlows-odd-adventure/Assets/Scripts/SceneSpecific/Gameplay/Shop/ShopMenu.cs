using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Gameplay;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class ShopMenu : Menu {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private ShopActionMenu _actionButtonMenu;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private SoundConfig _backgroundMusic;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            _cover.Hide(0.5f);

            var previousBackgroundMusicName = _audioPlayer.CurrentBackgroundMusicName;
            _audioPlayer.PauseBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(_backgroundMusic.Name);
            _audioPlayer.PlayBackgroundMusic();

            _camera.enabled = true;

            yield return Routine.WaitForSubroutine(_actionButtonMenu.BrowseRoutine(cancellationToken, this));

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));

            _camera.enabled = false;

            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(previousBackgroundMusicName);
            _audioPlayer.SoftResumeBackgroundMusic();
        }
    }
}
