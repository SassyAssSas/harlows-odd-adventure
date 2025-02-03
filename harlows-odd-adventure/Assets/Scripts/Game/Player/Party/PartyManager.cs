using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class PartyManager : MonoBehaviour {
        [SerializeField]
        private PartyFollower[] _partyFollowers = new PartyFollower[2];

        private CancellationTokenSource cts;

        private float movedDistance;

        private SessionModel _playerData;
        private Player _player;

        [Inject]
        private void Construct(Player player, SessionModel playerData) {
            _player = player;
            _playerData = playerData;
        }

        private void Awake() {
            cts = new();
        }

        private void Start() {
            foreach (var member in _partyFollowers) {
                member.Position = _player.Position;
            }

            Routine.Run(MovePartyMembersRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }

        private void OnValidate() {
            if (_partyFollowers.Length != 2) {
                Debug.LogWarning("There must be exactly 2 party followers.");
                Array.Resize(ref _partyFollowers, 2);
            }
        }

        public void AddFollower(Character character) {
            var display = _partyFollowers.FirstOrDefault(p => !p.gameObject.activeInHierarchy);

            if (display == null) {
                Debug.LogWarning("Couldn't add the party member. Party is full.");
            }
            else {
                display.gameObject.SetActive(true);
                display.AnimatorController = character.AnimatorController;

               
            }
        }

        public void Warp(Vector2 position) {
            _player.Position = position;

            foreach (var member in _partyFollowers) {
                member.Position = position;
            }

            movedDistance = 0f;
        }

        private IEnumerator<Routine> MovePartyMembersRoutine(CancellationToken cancellationToken) {
            var membersDistance = 1f;

            var wasMovingLastFrame = false;

            while (!cancellationToken.IsCancellationRequested) {
                if (_player.IsMoving) {
                    movedDistance += Time.deltaTime * 4f;

                    var state = new CharacterState(_player.MovementDirection, _player.FacingDirection, _player.MovementSpeed, Time.deltaTime, _player.IsRunning);

                    for (int i = 0; i < _partyFollowers.Length; i++) {
                        _partyFollowers[i].AppendState(state);

                        if (movedDistance >= membersDistance * (i + 1)) {
                            _partyFollowers[i].NextState();
                        }
                    }
                }
                else if (wasMovingLastFrame) {
                    foreach (var member in _partyFollowers) {
                        member.Idle();
                    }
                }

                wasMovingLastFrame = _player.IsMoving;

                yield return Routine.NextFrame();
            }
        }
    }
}
