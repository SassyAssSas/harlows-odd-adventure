using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using UnityEngine.UI;

namespace Violoncello.Harlow.Gameplay.Shop {
    public class ShopMenu : MonoBehaviour {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private ShopActionMenu _actionButtonMenu;

        [SerializeField]
        private Image _background;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private SoundConfig _backgroundMusic;

        private ShopConfig _shopConfig;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> OpenRoutine(ShopConfig shopConfig, CancellationToken cancellationToken = default) {
            _background.sprite = shopConfig.Background;

            _cover.Hide(0.5f);

            var previousBackgroundMusicName = _audioPlayer.CurrentBackgroundMusicName;
            _audioPlayer.PauseBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(_backgroundMusic.Name);
            _audioPlayer.PlayBackgroundMusic();

            _camera.enabled = true;

            yield return Routine.WaitForSubroutine(_actionButtonMenu.BrowseRoutine(shopConfig, cancellationToken));

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));

            _camera.enabled = false;

            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(previousBackgroundMusicName);
            _audioPlayer.SoftResumeBackgroundMusic();
        }
    }
}
