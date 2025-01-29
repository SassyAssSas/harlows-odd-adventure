using UnityEngine;
using Violoncello.Routines;
using System.Collections.Generic;
using System.Threading;

namespace Violoncello.Bluename {
    public class InputManager : MonoBehaviour {
        [Header("Services")]
        [SerializeField]
        private AudioPlayer _audioPlayer;

        [Header("Objects")]
        [SerializeField]
        private Player _player;

        [SerializeField]
        private Party _party;

        [SerializeField]
        private NavigationMenu _navigationMenu;

        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private CanvasGroup _soulMeme;

        [SerializeField]
        private GameObject _encounterMark;

        [SerializeField]
        private CameraBehaviour _mainCamera;

        [SerializeField]
        private Textbox _textBox;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Cover _encounterCover;

        [SerializeField]
        private Dialogue _testDialogue;

        [SerializeField]
        private EncounterManager _encounterRunner;

        private CancellationTokenSource cts;

        private void Awake() {
            cts = new();

            Application.targetFrameRate = -1;

            _player.OnHitRoomExitObject += OnPlayerHitTrigger;
        }

        private void Start() {
            Routine.Run(UpdateRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();

            _player.OnHitRoomExitObject -= OnPlayerHitTrigger;
        }

        private IEnumerator<Routine> UpdateRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(PlayIntroRoutine(cancellationToken));

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_navigationMenu.BrowseRoutine(cancellationToken));

                _player.AttemptMove();

                if (_player.TryInteract(out IInteractable interactable)) {
                    yield return Routine.WaitForSubroutine(interactable.PerformInteractionRoutine(cancellationToken));

                    yield return Routine.NextFrame();
                }



                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> PlayIntroRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(0.2f, cancellationToken);

            _cover.Hide(1.5f);

            _audioPlayer.SetSoundVolume("mus-location-main", 0f);

            yield return Routine.WaitForSeconds(0.5f, cancellationToken);

            _audioPlayer.Play("mus-location-main");

            yield return Routine.WaitForSubroutine(_audioPlayer.EaseSoundVolumeToDefaultRoutine("mus-location-main"));

            yield return Routine.WaitForSeconds(0.75f, cancellationToken);

            yield return Routine.WaitForSubroutine(InteractionRoutine(_testDialogue, cancellationToken));
        }

        private IEnumerator<Routine> PrepareEncountersRoutine(CancellationToken cancellationToken) {
            float encounterPoints;
            float nextEncounterPointsThreshold;

            while (!cancellationToken.IsCancellationRequested) {
                encounterPoints = 0f;
                nextEncounterPointsThreshold = Random.Range(10, 12);

                while (encounterPoints < nextEncounterPointsThreshold) {
                    if (_player.IsMoving) {
                        encounterPoints += _player.IsRunning
                            ? Time.deltaTime * 2
                            : Time.deltaTime;
                    }

                    yield return Routine.NextFrame();
                }

                _player.DisableInput();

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

                yield return Routine.WaitForSubroutine(_encounterRunner.StartEncounterRoutine(Difficulty.Ruins));

                _mainCamera.enabled = true;

                _soul.gameObject.SetActive(false);
                _player.gameObject.SetActive(true);

                _encounterCover.Hide(0.5f);

                _audioPlayer.SetSoundVolume("mus-location-main", 0f);
                _audioPlayer.Resume("mus-location-main");
                _audioPlayer.EaseSoundVolumeToDefault("mus-location-main");

                _player.EnableInput();

                yield return Routine.NextFrame();
            }
        }

        private void OnPlayerHitTrigger(Player sender, RoomExit exit) {
            Routine.Run(RoomExitRoutine(exit));
        }

        private IEnumerator<Routine> InteractionRoutine(Dialogue dialogue, CancellationToken cancellationToken) {
            _player.DisableInput();
            _audioPlayer.EaseSoundVolumeToDialogue("mus-location-main");

            _textBox.Show();

            yield return Routine.WaitForSubroutine(_textBox.PlayDialogue(dialogue, cancellationToken));
            
            _textBox.Hide();

            _player.EnableInput();

            _audioPlayer.EaseSoundVolumeToDefault("mus-location-main");
        }

        private IEnumerator<Routine> RoomExitRoutine(RoomExit exit) {
            _player.DisableInput();

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.25f));

            exit.TargetRoom.SetActive(true);
            exit.OwnRoom.SetActive(false);

            _party.Warp(exit.GetPlayerTargetPosition());
            _mainCamera.SetPosition(exit.GetCameraTargetPosition());

            _player.EnableInput();

            yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.25f));
        }
    }
}
