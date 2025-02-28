using System;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class PartyManager : MonoBehaviour {
        [SerializeField]
        private PartyFollower[] _partyFollowers = new PartyFollower[2];

        private Player _player;

        private float movedDistance;
        private bool wasMovingLastFrame = false;

        private const float MembersDistance = 1f;

        [Inject]
        private void Construct(Player player) {
            _player = player;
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

        public void RemoveFollowers() {
            foreach (var follower in _partyFollowers) {
                follower.gameObject.SetActive(false);
            }
        }

        public void WarpToPlayer() {
            foreach (var member in _partyFollowers) {
                member.ClearStates();
                member.SetRawPosition(_player.RawPosition);
            }

            movedDistance = 0f;
        }

        public void MovePartyMembersSex() {
            if (_player.IsMoving) {
                movedDistance += Time.deltaTime * _player.WalkingSpeed;   
            }

            for (int i = 0; i < _partyFollowers.Length; i++) {
                if (movedDistance >= MembersDistance * (i + 1)) {
                    _partyFollowers[i].Move(_player.RoundPositionDelta, _player.FacingDirection, _player.IsRunning);
                }
            }
        }

        public void MovePartyMembers() {
            if (_player.IsMoving) {
                movedDistance += Time.deltaTime * _player.WalkingSpeed;

                var state = new CharacterState(_player.RoundPosition, _player.MovementDirection, _player.FacingDirection, _player.IsRunning);
                
                for (int i = 0; i < _partyFollowers.Length; i++) {
                    _partyFollowers[i].AppendState(state);

                    if (movedDistance >= MembersDistance * (i + 1)) {
                        _partyFollowers[i].NextState();
                    }
                }
            }
            else if (wasMovingLastFrame) {
                foreach (var follower in _partyFollowers) {
                    follower.Idle();
                }
            }

            wasMovingLastFrame = _player.IsMoving;
        }
    }
}
