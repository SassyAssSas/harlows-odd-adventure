using UnityEngine;
using Violoncello.Routines;
using System.Collections.Generic;
using System.Threading;
using Zenject;
using Violoncello.Bluename.Saves;
using Violoncello.Bluename.Encounters;

namespace Violoncello.Bluename {
    public class GameplayRoot : MonoBehaviour {
        [SerializeField]
        private PartyManager _party;

        [SerializeField]
        private NavigationMenu _navigationMenu;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Dialogue _introDialogue;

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
        private PartyManager _partyManager;
        private ProjectModel _projectModel;
        private SaveManager _saveManager;
        private RoomManager _roomManager;

        [Inject]
        private void Construct(Player player, AudioPlayer audioPlayer, Textbox textbox, SaveManager saveManager, ProjectModel projectModel, PartyManager partyManager, RoomManager roomManager) {
            _player = player;
            _audioPlayer = audioPlayer;
            _textbox = textbox;
            _saveManager = saveManager;
            _projectModel = projectModel;
            _partyManager = partyManager;
            _roomManager = roomManager;
        }

        private void Awake() {
            cts = new();
        }

        private void Start() {
            Routine.Run(StartRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }

        private IEnumerator<Routine> StartRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(_saveManager.InitializeSessionRoutine(_projectModel.CurrentSaveFileID));

            yield return Routine.WaitForSubroutine(PlayIntroRoutine(cancellationToken));

            Routine.Run(UpdateRoutine(cancellationToken));
            Routine.Run(SecondaryUpdateRoutine(cancellationToken));
        }

        private IEnumerator<Routine> UpdateRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _player.AttemptMove();

                if (_player.TryHitExitTrigger(out RoomExit exit)) {
                    _encounterStarter.ResetWalkedDistanceCounter();

                    yield return Routine.WaitForSubroutine(RoomExitRoutine(exit));
                }

                yield return Routine.WaitForSubroutine(_player.AttemptInteractRoutine(cancellationToken));

                yield return Routine.WaitForSubroutine(_encounterStarter.TryStartEncounterRoutine(cancellationToken));

                yield return Routine.WaitForSubroutine(_navigationMenu.BrowseRoutine(cancellationToken));

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SecondaryUpdateRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _partyManager.MovePartyMembers();

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> PlayIntroRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(0.2f, cancellationToken);

            _cover.Hide(1.5f);

            _audioPlayer.Stop(_backgroundMusic.Name);
            _audioPlayer.SetBackgroundMusic(_backgroundMusic.Name);
            _audioPlayer.SetBackgroundMusicVolume(0f);

            yield return Routine.WaitForSeconds(0.5f, cancellationToken);

            _audioPlayer.PlayBackgroundMusic();

            yield return Routine.WaitForSubroutine(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());

            yield return Routine.WaitForSeconds(0.25f, cancellationToken);

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_introDialogue, cancellationToken));

            _textbox.Hide();
        }

        private IEnumerator<Routine> RoomExitRoutine(RoomExit exit) {
            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.25f));

            var playerTargetPosition = exit.GetPlayerTargetPosition(); // We need to save these because exit is going to be destroyed after switching rooms 
            var cameraTargetPosition = exit.GetCameraTargetPosition();

            yield return Routine.WaitForSubroutine(_roomManager.SetActiveRoomRoutine(exit.TargetRoom));

            _player.RawPosition = playerTargetPosition;
            _party.WarpToPlayer();
            _mainCamera.SetPosition(cameraTargetPosition);

            yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.25f));
        }
    }
}
