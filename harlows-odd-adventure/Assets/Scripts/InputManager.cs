using UnityEngine;
using Violoncello.Routines;
using System.Collections.Generic;
using System.Threading;
using Zenject;
using Violoncello.Bluename.Saves;
using System;

namespace Violoncello.Bluename {
    public class InputManager : MonoBehaviour {
        [SerializeField]
        private PartyManager _party;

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

        private Player _player;
        private AudioPlayer _audioPlayer;
        private Textbox _textbox;
        private ProjectModel _projectModel;
        private SaveManager _saveManager;

        [Inject]
        private void Construct(Player player, AudioPlayer audioPlayer, Textbox textbox, SaveManager saveManager, ProjectModel projectModel) {
            _player = player;
            _audioPlayer = audioPlayer;
            _textbox = textbox;
            _saveManager = saveManager;
            _projectModel = projectModel;
        }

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
            _saveManager.InitializeSessionFromSaveFile(_projectModel.CurrentSaveFileID);

            yield return Routine.WaitForSubroutine(PlayIntroRoutine(cancellationToken));

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_encounterStarter.TryStartEncounterRoutine(cancellationToken));

                yield return Routine.WaitForSubroutine(_navigationMenu.BrowseRoutine(cancellationToken));

                yield return Routine.WaitForSubroutine(_player.AttemptInteractRoutine(cancellationToken));

                _player.AttemptMove();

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

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_testDialogue, cancellationToken));
            _textbox.Hide();
        }
        
        private void OnPlayerHitTrigger(Player sender, RoomExit exit) {
            Routine.Run(RoomExitRoutine(exit));
        }

        private IEnumerator<Routine> RoomExitRoutine(RoomExit exit) {
            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.25f));

            exit.TargetRoom.SetActive(true);
            exit.OwnRoom.SetActive(false);

            _party.Warp(exit.GetPlayerTargetPosition());
            _mainCamera.SetPosition(exit.GetCameraTargetPosition());

            yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.25f));
        }
    }
}
