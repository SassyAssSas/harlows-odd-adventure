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

        [SerializeField]
        private Image _catty;

        [SerializeField]
        private Image _bratty;

        private ShopConfig _shopConfig;

        private AudioPlayer _audioPlayer;

        [SerializeField]
        private bool _dance;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> OpenRoutine(ShopConfig shopConfig, CancellationToken cancellationToken = default) {
            _background.sprite = shopConfig.Background;

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            if (_dance) {
                Routine.Run(DanceRoutine(cts.Token));
            }
            
            _cover.Hide(0.5f);

            var previousBackgroundMusicName = _audioPlayer.CurrentBackgroundMusicName;
            _audioPlayer.PauseBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(_backgroundMusic.Name);
            _audioPlayer.PlayBackgroundMusic();

            _camera.enabled = true;

            yield return Routine.WaitForSubroutine(_actionButtonMenu.BrowseRoutine(shopConfig, cancellationToken));

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));

            _camera.enabled = false;

            cts.Cancel();
            cts.Dispose();

            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.SetBackgroundMusic(previousBackgroundMusicName);
            _audioPlayer.SoftResumeBackgroundMusic();
        }

        private IEnumerator<Routine> DanceRoutine(CancellationToken cancellationToken) {
            var cattyStartPosition = _catty.rectTransform.anchoredPosition;
            var brattyStartPosition = _bratty.rectTransform.anchoredPosition;

            var cattyTopPosition = _catty.rectTransform.anchoredPosition + new Vector2(0f, 3f);
            var cattyDownPosition = _catty.rectTransform.anchoredPosition + new Vector2(0f, -3f);

            var brattyTopPosition = _bratty.rectTransform.anchoredPosition + new Vector2(0f, 3f);
            var brattyDownPosition = _bratty.rectTransform.anchoredPosition + new Vector2(0f, -3f);

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = Mathf.Clamp01(elapsedTime + Time.deltaTime / 0.5f);

                var t = Easing.OutExpo(elapsedTime);

                _catty.rectTransform.anchoredPosition = Vector2.Lerp(cattyStartPosition, cattyDownPosition, t);
                _bratty.rectTransform.anchoredPosition = Vector2.Lerp(brattyStartPosition, brattyTopPosition, t);

                yield return Routine.NextFrame();
            }

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSeconds(0.25f);

                elapsedTime = 0f;

                while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                    elapsedTime = Mathf.Clamp01(elapsedTime + Time.deltaTime / 0.5f);

                    var t = Easing.OutSine(elapsedTime);

                    _catty.rectTransform.anchoredPosition = Vector2.Lerp(cattyDownPosition, cattyTopPosition, t);
                    _bratty.rectTransform.anchoredPosition = Vector2.Lerp(brattyTopPosition, brattyDownPosition, t);

                    yield return Routine.NextFrame();
                }

                yield return Routine.WaitForSeconds(0.25f);

                elapsedTime = 0f;

                while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                    elapsedTime = Mathf.Clamp01(elapsedTime + Time.deltaTime / 0.5f);

                    var t = Easing.OutSine(elapsedTime);

                    _catty.rectTransform.anchoredPosition = Vector2.Lerp(cattyTopPosition, cattyDownPosition, t);
                    _bratty.rectTransform.anchoredPosition = Vector2.Lerp(brattyDownPosition, brattyTopPosition, t);

                    yield return Routine.NextFrame();
                }
            }
        }
    }
}
