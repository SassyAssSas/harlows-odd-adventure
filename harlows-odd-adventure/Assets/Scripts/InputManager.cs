using UnityEngine;
using Violoncello.Routines;
using System.Collections.Generic;
using System.Threading;
using Zenject;

namespace Violoncello.Bluename {
    public class InputManager : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [Inject]
        private Textbox _textBox;

        [Header("Objects")]
        [SerializeField]
        private Player _player;

        [SerializeField]
        private Party _party;

        [SerializeField]
        private NavigationMenu _navigationMenu;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Dialogue _testDialogue;

        [SerializeField]
        private CameraBehaviour _mainCamera;

        [SerializeField]
        private EncounterStarter _encounterStarter;

        [SerializeField]
        private SoundConfig _backgroundMusic;

        private CancellationTokenSource cts;

        private float encounterPoints;
        private float encounterPointsThreshold;
        private bool startEncounter;

        private void Awake() {
            cts = new();
        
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
               // AccumulateEncounterPoints();

                if (startEncounter) {
                    startEncounter = false;

                    yield return Routine.WaitForSubroutine(_encounterStarter.StartEncounterRoutine(cancellationToken));
                }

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

            _audioPlayer.SetBackgroundMusic(_backgroundMusic.Name);
            _audioPlayer.SetBackgroundMusicVolume(0f);

            yield return Routine.WaitForSeconds(0.5f, cancellationToken);

            _audioPlayer.PlayBackgroundMusic();

            yield return Routine.WaitForSubroutine(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());

            yield return Routine.WaitForSeconds(0.75f, cancellationToken);

            _textBox.Show();

            yield return Routine.WaitForSubroutine(_textBox.PlayDialogue(_testDialogue, cancellationToken));

            _textBox.Hide();
        }

        private void AccumulateEncounterPoints() {
            if (_player.IsMoving) {
                encounterPoints += _player.IsRunning
                    ? Time.deltaTime * 2
                    : Time.deltaTime;
            }

            if (encounterPoints >= encounterPointsThreshold) {
                encounterPoints = 0f;

                startEncounter = true;
            }
        }

        private void OnPlayerHitTrigger(Player sender, RoomExit exit) {
            Routine.Run(RoomExitRoutine(exit));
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
