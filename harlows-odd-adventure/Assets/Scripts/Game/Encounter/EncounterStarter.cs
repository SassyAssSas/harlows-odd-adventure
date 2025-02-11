using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename.Encounters {
    public class EncounterStarter : MonoBehaviour {
        [SerializeField, Min(1)]
        private float _minEncounterDistanceThreshold;

        [SerializeField, Min(1)]
        private float _maxEncounterDistanceThreshold;
        [SerializeField]
        private PartyManager _party;

        [SerializeField]
        private Image _encounterHarlow;

        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private GameObject _encounterMark;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private CameraBehaviour _mainCamera;

        [SerializeField]
        private EncounterRunner _encounterRunner;

        private Vector2 playerPreviousPosition;
        private float playerMovedDistance;
        private float encounterDistanceThreshold;

        private Player _player;
        private SessionModel _playerData;
        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(Player player, SessionModel playerData, AudioPlayer audioPlayer, SessionModel sessionModel) {
            _player = player;
            _playerData = playerData;
            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }

        private void Start() {
            playerPreviousPosition = _player.RawPosition;
            encounterDistanceThreshold = Random.Range(_minEncounterDistanceThreshold, _maxEncounterDistanceThreshold);
        }

        public void ResetWalkedDistanceCounter() {
            playerMovedDistance = 0f;
        }

        public IEnumerator<Routine> TryStartEncounterRoutine(CancellationToken cancellationToken) {
            if (_player.IsMoving) {
                playerMovedDistance += Vector2.Distance(playerPreviousPosition, _player.RawPosition);

                playerPreviousPosition = _player.RawPosition;
            }

            if (playerMovedDistance >= encounterDistanceThreshold) {
                playerMovedDistance = 0f;
                encounterDistanceThreshold = Random.Range(_minEncounterDistanceThreshold, _maxEncounterDistanceThreshold);

                yield return Routine.WaitForSubroutine(StartEncounterRoutine(cancellationToken));
            }
        }

        private IEnumerator<Routine> StartEncounterRoutine(CancellationToken cancellationToken) {
            _audioPlayer.Pause("mus-location-main");

            _encounterMark.SetActive(true);
            _audioPlayer.PlayOneShot("sfx-encounter");

            yield return Routine.WaitForSeconds(0.5f);

            _cover.Show(0f);
            _encounterMark.SetActive(false);

            _soul.transform.position = _player.RawPosition;

            _encounterHarlow.sprite = _player.Sprite;
            _encounterHarlow.transform.position = _player.RawPosition;
            _encounterHarlow.gameObject.SetActive(true);

            for (int i = 0; i < 3; i++) {
                _soul.gameObject.SetActive(false);

                yield return Routine.WaitForSeconds(0.075f);

                _soul.gameObject.SetActive(true);
                _audioPlayer.PlayOneShot("sfx-vine-boom");

                yield return Routine.WaitForSeconds(0.075f);
            }

            _player.gameObject.SetActive(false);

            _audioPlayer.PlayOneShot("sfx-window-scare");

            _encounterHarlow.gameObject.SetActive(false);

            var soulAnimationElapsedTime = 0f;
            var soulStartPosition = _soul.anchoredPosition;

            while (soulAnimationElapsedTime < 1f) {
                soulAnimationElapsedTime = Mathf.Clamp01(soulAnimationElapsedTime + Time.deltaTime * 2);

                _soul.anchoredPosition = Vector2.Lerp(soulStartPosition, new Vector2(-273.01f, -212.6f), soulAnimationElapsedTime);

                yield return Routine.NextFrame();
            }

            yield return Routine.WaitForSeconds(0.1f);

            _mainCamera.enabled = false;

            var encounterId = Random.Range(0, _playerData.CurrentRoom.Encounters.Length);

            var survivedEncounter = new HeapContainer<bool>();

            yield return Routine.WaitForSubroutine(_encounterRunner.RunEncounterRoutine(survivedEncounter, _playerData.CurrentRoom.Encounters[encounterId], cancellationToken));

            if (!survivedEncounter) {
                yield return Routine.WaitForAsyncOperation(SceneManager.UnloadSceneAsync(_sessionModel.CurrentRoom.SceneName));

                SceneManager.LoadScene("persistent-gameplay");
                yield break;
            }

            _mainCamera.enabled = true;

            _soul.gameObject.SetActive(false);
            _player.gameObject.SetActive(true);

            _cover.Hide(0.5f);

            _audioPlayer.ResumeBackgroundMusic();
            _audioPlayer.SetBackgroundMusicVolume(0f);

            Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
        }
    }
}
