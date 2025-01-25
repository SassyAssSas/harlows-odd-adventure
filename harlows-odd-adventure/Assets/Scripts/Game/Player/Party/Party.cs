using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class Party : MonoBehaviour {
        [SerializeField]
        private Player _player;

        [SerializeField]
        private PartyMember[] _partyMembers;

        private CancellationTokenSource cts;

        private void Awake() {
            cts = new();
        }

        private void Start() {
            Routine.Run(MovePartyMembersRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }

        public void Warp(Vector2 position) {
            _player.Position = position;

            foreach (var member in _partyMembers) {
                member.Position = position;
            }
        }

        private IEnumerator<Routine> MovePartyMembersRoutine(CancellationToken cancellationToken) {
            var movedDistance = 0f;
            var membersDistance = 0.2f;

            var wasMovingLastFrame = false;

            var previousPlayerPosition = _player.Position;

            while (!cancellationToken.IsCancellationRequested) {
                if (_player.IsMoving) {
                    movedDistance += Vector2.Distance(_player.Position, previousPlayerPosition);

                    var state = new CharacterState(_player.MovementDirection, _player.FacingDirection, _player.MovementSpeed, Time.deltaTime, _player.IsRunning);

                    for (int i = 0; i < _partyMembers.Length; i++) {
                        _partyMembers[i].AppendState(state);

                        if (movedDistance >= membersDistance * (i + 1)) {
                            _partyMembers[i].NextState();
                        }
                    }

                    previousPlayerPosition = _player.Position;
                }
                else if (wasMovingLastFrame) {
                    foreach (var member in _partyMembers) {
                        member.Idle();
                    }
                }

                wasMovingLastFrame = _player.IsMoving;

                yield return Routine.NextFrame();
            }
        }
    }
}
