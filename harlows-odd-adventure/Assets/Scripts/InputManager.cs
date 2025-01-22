using UnityEngine;
using System.Collections;
using Violoncello.Routines;
using System.Collections.Generic;
using System.Threading;
using Zenject;
using Violoncello.Services;

namespace Violoncello.Bluename {
    public class InputManager : MonoBehaviour {
        [SerializeField]
        private Player _player;

        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private CanvasGroup _soulMeme;

        [SerializeField]
        private GameObject _encounterMark;

        [SerializeField]
        private CameraBehaviour _mainCamera;

        [SerializeField]
        private TextBox _textBox;

        [SerializeField]
        private AudioPlayer _audioPlayer;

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

            _player.OnHitInteractableObject += OnPlayerHitInteraction;
            _player.OnHitRoomExitObject += OnPlayerHitTrigger;
        }

        private void Start() {
            Routine.Run(StartRoutine);
            Routine.Run(PrepareEncountersRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();

            _player.OnHitInteractableObject -= OnPlayerHitInteraction;
            _player.OnHitRoomExitObject -= OnPlayerHitTrigger;
        }

        private IEnumerator<Routine> StartRoutine() {
            yield return Routine.WaitForSeconds(0.2f);

            _cover.Hide(1.5f);

            _audioPlayer.SetSoundVolume("music", "here-we-are", 0f);

            yield return Routine.WaitForSeconds(0.5f);

            _audioPlayer.Play("music", "here-we-are");

            yield return Routine.WaitForSubroutine(_audioPlayer.EaseSoundVolumeToDefaultRoutine("music", "here-we-are"));

            yield return Routine.WaitForSeconds(0.75f);

            Routine.Run(InteractionRoutine(_testDialogue));
        }

        private IEnumerator<Routine> PrepareEncountersRoutine(CancellationToken cancellationToken) {
            float encounterPoints;
            float nextEncounterPointsThreshold;

            while (!cancellationToken.IsCancellationRequested) {
                encounterPoints = 0f;
                nextEncounterPointsThreshold = Random.Range(3, 5);

                while (encounterPoints < nextEncounterPointsThreshold) {
                    if (_player.IsMoving) {
                        encounterPoints += _player.IsRunning
                            ? Time.deltaTime * 2
                            : Time.deltaTime;
                    }

                    yield return Routine.NextFrame();
                }

                _player.DisableInput();

                _audioPlayer.Pause("music", "here-we-are");

                _encounterMark.SetActive(true);
                _audioPlayer.PlayOneShot("sfx", "encounter");

                yield return Routine.WaitForSeconds(0.5f);

                _encounterCover.Show(0f);
                _encounterMark.SetActive(false);

                _soul.transform.position = _player.Position;

                for (int i = 0; i < 3; i++) {
                    _soul.gameObject.SetActive(false);

                    yield return Routine.WaitForSeconds(0.05f);

                    _soul.gameObject.SetActive(true);
                    _audioPlayer.PlayOneShot("sfx", "vine-boom");

                    yield return Routine.WaitForSeconds(0.05f);
                }

                _player.gameObject.SetActive(false);
                
                _audioPlayer.PlayOneShot("sfx", "window-scare");

                _soulMeme.alpha = 1f;

                var soulAnimationElapsedTime = 0f;
                var soulStartPosition = _soul.anchoredPosition;

                while (soulAnimationElapsedTime < 1f) {
                    soulAnimationElapsedTime = Mathf.Clamp01(soulAnimationElapsedTime + Time.deltaTime * 2);

                    _soul.anchoredPosition = Vector2.Lerp(soulStartPosition, new Vector2(-136.5f, -106.3f), soulAnimationElapsedTime);
                    _soulMeme.alpha = Mathf.Lerp(1f, 0f, soulAnimationElapsedTime);

                    yield return Routine.NextFrame();
                }

                yield return Routine.WaitForSeconds(0.1f);

                _mainCamera.enabled = false;

                yield return Routine.WaitForSubroutine(_encounterRunner.StartEncounterRoutine(Difficulty.Ruins));

                _mainCamera.enabled = true;

                _soul.gameObject.SetActive(false);
                _player.gameObject.SetActive(true);

                _encounterCover.Hide(0f);

                _audioPlayer.Resume("music", "here-we-are");

                _player.EnableInput();

                yield return Routine.NextFrame();
            }
        }

        private void OnPlayerHitInteraction(Player sender, InteractableObject interactableObject) {
            Routine.Run(InteractionRoutine(interactableObject.Dialogue));
        }

        private void OnPlayerHitTrigger(Player sender, RoomExit exit) {
            Routine.Run(RoomExitRoutine(exit));
        }

        private IEnumerator<Routine> InteractionRoutine(Dialogue dialogue) {
            _player.DisableInput();
            _audioPlayer.EaseSoundVolumeToDialogue("music", "here-we-are");

            yield return Routine.WaitForSubroutine(_textBox.PlayDialogue(dialogue));

            _player.EnableInput();

            _audioPlayer.EaseSoundVolumeToDefault("music", "here-we-are");
        }

        private IEnumerator<Routine> RoomExitRoutine(RoomExit exit) {
            _player.DisableInput();

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.25f));

            exit.TargetRoom.SetActive(true);
            exit.OwnRoom.SetActive(false);

            _player.Position = exit.GetPlayerTargetPosition();
            _mainCamera.SetPosition(exit.GetCameraTargetPosition());

            _player.EnableInput();

            yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.25f));
        }
    }
}
