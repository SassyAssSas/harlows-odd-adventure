using UnityEngine;
using Violoncello.Routines;
using System.Collections.Generic;
using System.Threading;
using Zenject;
using Violoncello.Harlow.Global.UI;
using Violoncello.Harlow.Gameplay.Encounters;
using UnityEngine.SceneManagement;

namespace Violoncello.Harlow.Gameplay {
    public class GameplayRoot : MonoBehaviour {
        [SerializeField]
        private PartyManager _party;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Dialogue _introDialogue;

        [SerializeField]
        private EncounterStarter _encounterStarter;

        [SerializeField]
        private QuitMenu _quitMenu;

        [Header("Scene Enter")]
        [SerializeField, Min(0f)]
        private float _coverFadeOutDelaySeconds = 0.2f;

        [SerializeField, Min(0f)]
        private float _coverFadeOutTimeSeconds = 1.5f;

        [SerializeField, Min(0f)]
        private float _introDialogueDelaySeconds = 0.5f;

        [Header("Scene Quit")]
        [SerializeField, Min(0f)]
        private float _coverFadeInTimeSeconds = 1f;

        [SerializeField]
        private string _mainMenuSceneName;

        private CancellationTokenSource cts;

        private Player _player;
        private AudioPlayer _audioPlayer;
        private Textbox _textbox;
        private PartyManager _partyManager;
        private ProjectModel _projectModel;
        private SaveManager _saveManager;
        private MapView _mapView;
        private CameraBehaviour _mainCamera;
        private NavigationMenu _navigationMenu;

        [Inject]
        private void Construct(
            Player player,
            AudioPlayer audioPlayer,
            Textbox textbox,
            SaveManager saveManager,
            ProjectModel projectModel,
            PartyManager partyManager,
            MapView mapView,
            CameraBehaviour mainCamera,
            NavigationMenu navigationMenu
        ) {
            _player = player;
            _audioPlayer = audioPlayer;
            _textbox = textbox;
            _saveManager = saveManager;
            _projectModel = projectModel;
            _partyManager = partyManager;
            _mapView = mapView;
            _mainCamera = mainCamera;
            _navigationMenu = navigationMenu;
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

            Routine.Run(UpdateGroup1Routine(cancellationToken), new(0));
            Routine.Run(UpdateGroup2Routine(cancellationToken), new(1));
            Routine.Run(UpdateGroup3Routine(cancellationToken), new(2));

            Routine.Run(LateUpdateGroup1Routine(cancellationToken), new(0));
            Routine.Run(LateUpdateGroup2Routine(cancellationToken), new(1));
        }

        private IEnumerator<Routine> UpdateGroup1Routine(CancellationToken cancellationToken) {
            var wantsToQuit = new HeapContainer<bool>();

            while (!cancellationToken.IsCancellationRequested) {
                _player.AttemptMove();

                _mapView.UpdateOpacity();

                if (_player.WasRoomExitTriggerHitThisFrame(out RoomExit exit)) {
                    yield return Routine.WaitForSubroutine(exit.PerformRoomSwitchRoutine());

                    _encounterStarter.ResetWalkedDistanceCounter();
                    _encounterStarter.RegenerateDistanceThreshold();

                    yield return Routine.NextFrame();

                    continue;
                }

                if (_player.WasTriggerHitThisFrame(out Trigger trigger)) {
                    yield return Routine.WaitForSubroutine(trigger.PerformRoutine(cancellationToken));

                    yield return Routine.NextFrame();

                    continue;
                }

                yield return Routine.WaitForSubroutine(_player.AttemptInteractRoutine(cancellationToken));

                yield return Routine.WaitForSubroutine(_encounterStarter.AttemptStartEncounterRoutine(new(), cancellationToken));

                yield return Routine.WaitForSubroutine(_navigationMenu.BrowseRoutine(cancellationToken));

                yield return Routine.WaitForSubroutine(_quitMenu.TryBrowseRoutine(wantsToQuit, cancellationToken));

                if (wantsToQuit) {
                    var asyncOperation = SceneManager.LoadSceneAsync(_mainMenuSceneName);
                    asyncOperation.allowSceneActivation = false;

                    yield return Routine.WaitForAll(
                        _cover.ShowRoutine(_coverFadeInTimeSeconds, cancellationToken),
                        _audioPlayer.EaseBackgroundMusicVolumeToDeafRoutine()
                    );
                    
                    asyncOperation.allowSceneActivation = true;

                    break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> UpdateGroup2Routine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _player.UpdateFrameValues();

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> UpdateGroup3Routine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _partyManager.MovePartyMembers();

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> LateUpdateGroup1Routine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _mainCamera.FollowPlayer();

                if (_player.WasCameraBoundsSwitchTriggerHitThisFrame(out CameraBoundsSwitchTrigger trigger)) {
                    yield return Routine.WaitForSubroutine(trigger.PerformRoutine(cancellationToken));
                }

                yield return Routine.WaitForLateUpdate();
            }
        }

        private IEnumerator<Routine> LateUpdateGroup2Routine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _player.UpdateLateUpdateValues();

                yield return Routine.WaitForLateUpdate();
            }
        }

        private IEnumerator<Routine> PlayIntroRoutine(CancellationToken cancellationToken) {
            _audioPlayer.SetBackgroundMusicVolume(0f);

            yield return Routine.WaitForSeconds(_coverFadeOutDelaySeconds, cancellationToken);

            _cover.Hide(_coverFadeOutTimeSeconds);

            if (_projectModel.CurrentSaveFileID == -1) {
                yield return Routine.WaitForSubroutine(_audioPlayer.EaseBackgroundMusicVolumeToDialogueRoutine());

                yield return Routine.WaitForSeconds(_introDialogueDelaySeconds, cancellationToken);

                _textbox.Show();

                yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_introDialogue, cancellationToken));

                _textbox.Hide();
            }
            else {
                Routine.Run(_audioPlayer.EaseBackgroundMusicVolumeToDefaultRoutine());
            }
        }
    }
}
