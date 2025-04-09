using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using static Codice.CM.Common.CmCallContext;

namespace Violoncello.Harlow.Gameplay {
    public class StatMenu : Menu {
        [SerializeField]
        private CharacterStatsDisplay _statsDisplay;

        [SerializeField]
        private ListButtonSelector _characterSelector2;

        [SerializeField]
        private RawImage _characterSelector2Marker;

        [SerializeField]
        private ListButtonSelector _characterSelector3;

        [SerializeField]
        private RawImage _characterSelector3Marker;

        private InputService input;

        private SessionModel _playerData;
        private GameData _gameData;

        [Inject]
        private void Construct(SessionModel playerData, GameData gameData) {
            _playerData = playerData;
            _gameData = gameData;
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

            if (_playerData.PartyMembers.Count > 1) {
                var marker = _playerData.PartyMembers.Count == 2
                    ? _characterSelector2Marker
                    : _characterSelector3Marker;

                var characterSelector = _playerData.PartyMembers.Count == 2
                    ? _characterSelector2
                    : _characterSelector3;

                characterSelector.gameObject.SetActive(true);

                characterSelector.SetButtonsContent(_playerData.PartyMembers.Count, (id, button) => {
                    var imageButton = (ImageButton)button;

                    imageButton.Sprite = _playerData.PartyMembers[id].Config.Icon;
                    imageButton.SelectedColor = _playerData.PartyMembers[id].Config.AssociatedColor;
                });

                var onButtonSwitch = new Action<int, int>((previousId, currentId) => {
                    _statsDisplay.Initialize(_playerData.PartyMembers[currentId]);
                    marker.color = _playerData.PartyMembers[currentId].AssociatedColor;
                });

                onButtonSwitch?.Invoke(0, 0);

                var confirmedSelection = new HeapContainer<bool>();
                var selectedId = new HeapContainer<int>();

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

                    yield return Routine.NextFrame();
                }

                characterSelector.gameObject.SetActive(false);
            }
            else {
                _statsDisplay.Initialize(_playerData.PartyMembers[0]);

                while (!cancellationToken.IsCancellationRequested) {
                    if (input.Player.X.WasPressedThisFrame()) {
                        break;
                    }

                    if (input.Player.Z.WasPressedThisFrame()) {
                        // Show skills
                    }

                    yield return Routine.NextFrame();
                }
            }
            

            gameObject.SetActive(false);
        }
    }
}
