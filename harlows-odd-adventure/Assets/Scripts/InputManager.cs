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
        private GameObject _soul;

        [SerializeField]
        private GameObject _encounterMark;

        [SerializeField]
        private CameraBehaviour _mainCamera;

        [SerializeField]
        private CameraBehaviour _encounterCamera;

        [SerializeField]
        private TextBox _textBox;

        [SerializeField]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Dialogue _testDialogue;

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
                nextEncounterPointsThreshold = Random.Range(8, 12);

                while (encounterPoints < nextEncounterPointsThreshold) {
                    if (_player.IsMoving) {
                        encounterPoints += _player.IsRunning
                            ? Time.deltaTime * 2
                            : Time.deltaTime;
                    }

               //     Debug.Log(encounterPoints);

                    yield return Routine.NextFrame();
                }

                _player.DisableInput();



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
