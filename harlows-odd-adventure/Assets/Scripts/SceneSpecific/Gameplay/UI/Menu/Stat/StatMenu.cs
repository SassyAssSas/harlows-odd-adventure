using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class StatMenu : Menu {
        [SerializeField]
        private CharacterStatsDisplay _statsDisplay;

        [SerializeField]
        private StatSkillsMenu _skillMenu;

        [SerializeField]
        private ListButtonSelector _characterSelector2;

        [SerializeField]
        private RawImage _characterSelector2Marker;

        [SerializeField]
        private ListButtonSelector _characterSelector3;

        [SerializeField]
        private RawImage _characterSelector3Marker;

        [SerializeField]
        private SoundConfig _confirmSound;

        private InputService input;

        private SessionModel _sessionModel;
        private GameData _gameData;
        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(SessionModel playerData, GameData gameData, AudioPlayer audioPlayer) {
            _sessionModel = playerData;
            _gameData = gameData;
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();
            input.Enable();
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken) {
            gameObject.SetActive(true);
            _statsDisplay.gameObject.SetActive(true);

            if (_sessionModel.PartyMembers.Count > 1) {
                _statsDisplay.SetGoldStatVisible(false);

                var marker = _sessionModel.PartyMembers.Count == 2
                    ? _characterSelector2Marker
                    : _characterSelector3Marker;

                var characterSelector = _sessionModel.PartyMembers.Count == 2
                    ? _characterSelector2
                    : _characterSelector3;

                characterSelector.gameObject.SetActive(true);

                characterSelector.SetButtonsContent(_sessionModel.PartyMembers.Count, (id, button) => {
                    var imageButton = (ImageButton)button;

                    imageButton.Sprite = _sessionModel.PartyMembers[id].Config.Icon;
                    imageButton.SelectedColor = _sessionModel.PartyMembers[id].Config.AssociatedColor;
                });

                var onButtonSwitch = new Action<int, int>((previousId, currentId) => {
                    _statsDisplay.Initialize(_sessionModel.PartyMembers[currentId], _sessionModel.Gold, _sessionModel.Kills);
                    marker.color = _sessionModel.PartyMembers[currentId].AssociatedColor;
                });

                onButtonSwitch?.Invoke(0, 0);

                var confirmedSelection = new HeapContainer<bool>();
                var selectedId = new HeapContainer<int>();

                yield return Routine.NextFrame();

                while (!cancellationToken.IsCancellationRequested) {
                    yield return Routine.WaitForSubroutine(characterSelector.SelectButtonRoutine(
                        confirmedSelection: confirmedSelection,
                        selectedContentId: selectedId, 
                        cancellationToken: cancellationToken, 
                        onButtonSwitch: onButtonSwitch
                    ));

                    if (!confirmedSelection) {
                        break;
                    }

                    yield return Routine.WaitForSubroutine(ShowSkilsRoutine(_sessionModel.PartyMembers[selectedId], cancellationToken));

                    yield return Routine.NextFrame();
                }

                characterSelector.gameObject.SetActive(false);
            }
            else {
                _statsDisplay.SetGoldStatVisible(true);
                _statsDisplay.Initialize(_sessionModel.PartyMembers[0], _sessionModel.Gold, _sessionModel.Kills);

                yield return Routine.NextFrame();

                while (!cancellationToken.IsCancellationRequested) {
                    if (input.Player.X.WasPressedThisFrame()) {
                        break;
                    }

                    if (input.Player.Z.WasPressedThisFrame()) {
                        _audioPlayer.PlayOneShot(_confirmSound.Name);

                        yield return Routine.WaitForSubroutine(ShowSkilsRoutine(_sessionModel.PartyMembers[0], cancellationToken));
                    }

                    yield return Routine.NextFrame();
                }
            }
            

            gameObject.SetActive(false);
        }

        private IEnumerator<Routine> ShowSkilsRoutine(CharacterModel characterModel, CancellationToken cancellationToken) {
            _statsDisplay.gameObject.SetActive(false);

            yield return Routine.WaitForSubroutine(_skillMenu.BrowseRoutine(characterModel, cancellationToken));

            _statsDisplay.gameObject.SetActive(true);
        }
    }
}
