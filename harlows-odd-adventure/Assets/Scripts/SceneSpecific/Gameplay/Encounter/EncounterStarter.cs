using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using System.Linq;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterStarter : MonoBehaviour {
        [SerializeField]
        private PartyManager _party;

        [SerializeField]
        private EncounterHarlowView _encounterHarlowView;

        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private GameObject _encounterMark;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private CameraBehaviour _mainCamera;

        [SerializeField]
        private EncounterPresenter _encounterRunner;

        [Header("Ominous Sound")]
        [SerializeField]
        private SoundConfig _ominousSound;

        [SerializeField, Min(0f)]
        private float _ominousSoundDelaySeconds;

        [field: Header("Debug")]
        [field: SerializeField]
        public bool EnableEncounters { get; set; } = true;

        private int _stage;

        private Vector2 playerPreviousPosition;
        private float playerMovedDistance;
        private float encounterDistanceThreshold;

        private Player _player;
        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;
        private PartyManager _partyManager;

        [Inject]
        private void Construct(Player player, SessionModel sessionModel, AudioPlayer audioPlayer, PartyManager partyManager) {
            _player = player;
            _sessionModel = sessionModel;
            _audioPlayer = audioPlayer;
            _partyManager = partyManager;
        }
        
        public void ResetWalkedDistanceCounter() {
            playerPreviousPosition = _player.RawPosition;
            playerMovedDistance = 0f;
        }

        public void SetDistanceThreshold(float value) {
            encounterDistanceThreshold = value;
        }
        
        public void RegenerateDistanceThreshold() {
            var margin = Random.Range(-_sessionModel.CurrentRoom.WalkDistanceForEncounterMargin, _sessionModel.CurrentRoom.WalkDistanceForEncounterMargin);
            var averageDistance = _sessionModel.PartyMembers.All(m => m.Level >= _sessionModel.CurrentRoom.IncreaseAverageDistanceAtLevel)
                ? _sessionModel.CurrentRoom.AverageWalkDistanceForEncounter * 2f
                : _sessionModel.CurrentRoom.AverageWalkDistanceForEncounter;

            encounterDistanceThreshold = averageDistance + margin;
        }

        public IEnumerator<Routine> AttemptStartEncounterRoutine(HeapContainer<EncounterResult> result, CancellationToken cancellationToken) {
            if (!_sessionModel.KilledStageTrafficCone || !EnableEncounters || _sessionModel.CurrentRoom.Difficulty == Difficulty.Safe) {
                yield break;
            }

            if (_player.IsMoving.Value) {
                playerMovedDistance += Vector2.Distance(playerPreviousPosition, _player.RawPosition);

                playerPreviousPosition = _player.RawPosition;
            }

            if (playerMovedDistance >= encounterDistanceThreshold) {
                ResetWalkedDistanceCounter();

                var encounters = _sessionModel.CurrentRoom.GetFilteredEncounters(_sessionModel);

                if (encounters.Count == 0) {
                    Debug.Log("Found no fitting encounters.");
                    yield break;
                }

                var encounter = encounters[Random.Range(0, encounters.Count)];

                yield return Routine.WaitForSubroutine(StartEncounterRoutine(encounter, result, cancellationToken));
            }
        }

        public IEnumerator<Routine> ForceStartEncounterRoutine(
            EncounterStrategy encounter,
            HeapContainer<EncounterResult> result,
            CancellationToken cancellationToken = default,
            bool harlowInTheMiddle = false,
            bool canFlee = true,
            bool hideCoverAfterwards = true,
            bool resumeBackgroundMusicAfterVictory = true,
            bool resumeBackgroundMusicAfterDefeat = true
        ) {
            _stage = CalculateCurrentStage();

            ResetWalkedDistanceCounter();
            RegenerateDistanceThreshold();

            yield return Routine.WaitForSubroutine(StartEncounterRoutine(
                encounter: encounter,
                result: result,
                cancellationToken: cancellationToken,
                harlowInTheMiddle: harlowInTheMiddle,
                canFlee: canFlee,
                hideCoverAfterwards: hideCoverAfterwards,
                resumeBackgroundMusicAfterVictory: resumeBackgroundMusicAfterVictory,
                resumeBackgroundMusicAfterDefeat: resumeBackgroundMusicAfterDefeat
            ));

            Routine.Run(OnEncounterFinishedRoutine(cancellationToken));
        }

        private IEnumerator<Routine> StartEncounterRoutine(
            EncounterStrategy encounter,
            HeapContainer<EncounterResult> result,
            CancellationToken cancellationToken = default,
            bool harlowInTheMiddle = false,
            bool canFlee = true,
            bool hideCoverAfterwards = true,
            bool resumeBackgroundMusicAfterVictory = true,
            bool resumeBackgroundMusicAfterDefeat = true
        ) {
            _stage = CalculateCurrentStage();

            _audioPlayer.PauseBackgroundMusic(); 

            _encounterMark.SetActive(true);
            _audioPlayer.PlayOneShot("sfx-encounter"); // TODO: Replace hardcoded sound names

            yield return Routine.WaitForSeconds(0.5f);

            _cover.Show(0f);
            _encounterMark.SetActive(false);

            if (!harlowInTheMiddle) {
                _soul.transform.position = _player.RawPosition;
                _encounterHarlowView.SetFacingDirection(_player.FacingDirection.Value);
                _encounterHarlowView.transform.position = _player.RawPosition;
            }
            else {
                _soul.transform.position = _mainCamera.RoundPosition;
                _encounterHarlowView.SetFacingDirection(Vector2.down);
                _encounterHarlowView.transform.position = _mainCamera.RoundPosition;
            }

            _encounterHarlowView.gameObject.SetActive(true);

            for (int i = 0; i < 3; i++) {
                _soul.gameObject.SetActive(false);

                yield return Routine.WaitForSeconds(0.075f);

                _soul.gameObject.SetActive(true);
                _audioPlayer.PlayOneShot("sfx-vine-boom");

                yield return Routine.WaitForSeconds(0.075f);
            }

            _player.gameObject.SetActive(false);

            _audioPlayer.PlayOneShot("sfx-window-scare");

            _encounterHarlowView.gameObject.SetActive(false);

            var soulAnimationElapsedTime = 0f;
            var soulStartPosition = _soul.anchoredPosition;

            while (soulAnimationElapsedTime < 1f) {
                soulAnimationElapsedTime = Mathf.Clamp01(soulAnimationElapsedTime + Time.deltaTime * 2);

                _soul.anchoredPosition = Vector2.Lerp(soulStartPosition, new Vector2(-273.01f, -212.6f), soulAnimationElapsedTime);

                yield return Routine.NextFrame();
            }

            yield return Routine.WaitForSeconds(0.1f);

            yield return Routine.WaitForSubroutine(_encounterRunner.RunEncounterRoutine(encounter, canFlee, result, cancellationToken));

            _soul.gameObject.SetActive(false);
            _player.gameObject.SetActive(true);

            _partyManager.WarpToPlayer();

            if (hideCoverAfterwards) {
                _cover.Hide(0.5f);
            }

            if (result != EncounterResult.Defeat && resumeBackgroundMusicAfterVictory) {
                _audioPlayer.SetBackgroundMusicVolume(0f);

                yield return Routine.NextFrame();

                _audioPlayer.PlayOrResumeBackgroundMusic();

                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }
            else if (result == EncounterResult.Defeat && resumeBackgroundMusicAfterDefeat) {
                _audioPlayer.SetBackgroundMusic(_sessionModel.CurrentRoom.Music.Name);
                _audioPlayer.SetBackgroundMusicVolume(0f);

                yield return Routine.NextFrame();

                _audioPlayer.PlayOrResumeBackgroundMusic();

                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }

            Routine.Run(OnEncounterFinishedRoutine(cancellationToken));
        }

        private IEnumerator<Routine> OnEncounterFinishedRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_ominousSoundDelaySeconds, cancellationToken); 

            if (_stage < CalculateCurrentStage() && !cancellationToken.IsCancellationRequested) {
                _audioPlayer.PlayOneShot(_ominousSound.Name);
            }
        }

        private int CalculateCurrentStage() {
            return _sessionModel.PartyMembers.Min(c => Mathf.FloorToInt((c.Level - 1f) / 4f));
        }
    }
}
