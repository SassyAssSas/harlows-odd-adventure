using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class EncounterStarter : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private Player _player;

        [SerializeField]
        private Party _party;

        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private CanvasGroup _soulMeme;

        [SerializeField]
        private GameObject _encounterMark;

        [SerializeField]
        private Cover _encounterCover;

        [SerializeField]
        private CameraBehaviour _mainCamera;

        [SerializeField]
        private EncounterRunner _encounterRunner;

        public IEnumerator<Routine> StartEncounterRoutine(CancellationToken cancellationToken) {
            _audioPlayer.Pause("mus-location-main");

            _encounterMark.SetActive(true);
            _audioPlayer.PlayOneShot("sfx-encounter");

            yield return Routine.WaitForSeconds(0.5f);

            _encounterCover.Show(0f);
            _encounterMark.SetActive(false);

            _soul.transform.position = _player.Position;

            for (int i = 0; i < 3; i++) {
                _soul.gameObject.SetActive(false);

                yield return Routine.WaitForSeconds(0.075f);

                _soul.gameObject.SetActive(true);
                _audioPlayer.PlayOneShot("sfx-vine-boom");

                yield return Routine.WaitForSeconds(0.05f);
            }

            _player.gameObject.SetActive(false);

            _audioPlayer.PlayOneShot("sfx-window-scare");

            _soulMeme.alpha = 1f;

            var soulAnimationElapsedTime = 0f;
            var soulStartPosition = _soul.anchoredPosition;

            while (soulAnimationElapsedTime < 1f) {
                soulAnimationElapsedTime = Mathf.Clamp01(soulAnimationElapsedTime + Time.deltaTime * 2);

                _soul.anchoredPosition = Vector2.Lerp(soulStartPosition, new Vector2(-273.01f, -212.6f), soulAnimationElapsedTime);
                _soulMeme.alpha = Mathf.Lerp(1f, 0f, soulAnimationElapsedTime);

                yield return Routine.NextFrame();
            }

            yield return Routine.WaitForSeconds(0.1f);

            _mainCamera.enabled = false;

            yield return Routine.WaitForSubroutine(_encounterRunner.AttemptStartEncounterRoutine(Difficulty.Ruins, cancellationToken));

            _mainCamera.enabled = true;

            _soul.gameObject.SetActive(false);
            _player.gameObject.SetActive(true);

            _encounterCover.Hide(0.5f);

            _audioPlayer.ResumeBackgroundMusic();
            _audioPlayer.SetBackgroundMusicVolume(0f);

            Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
        }
    }
}
