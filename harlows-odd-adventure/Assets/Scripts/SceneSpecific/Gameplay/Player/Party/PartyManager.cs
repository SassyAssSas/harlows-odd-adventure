using System;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class PartyManager : MonoBehaviour {
        [SerializeField]
        private PartyFollower[] _partyFollowers = new PartyFollower[2];

        private float movedDistance;

        private const float MembersDistance = 1f;

        private Player _player;

        private bool wasMovingLastFrame;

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
            var follower = _partyFollowers.FirstOrDefault(p => !p.gameObject.activeInHierarchy);

            if (follower == null) {
                Debug.LogWarning("Couldn't add the party member. Party is full.");
            }
            else {
                follower.gameObject.SetActive(true);
                follower.SetCharacterConfig(character);

            }
        }

        public void RemoveFollowers() {
            foreach (var follower in _partyFollowers) {
                follower.gameObject.SetActive(false);
            }
        }

        public void WarpToPlayer() {
            foreach (var member in _partyFollowers) {
                member.Warp(_player.RoundPosition);
                member.ClearStates();
                member.FaceDirection(_player.FacingDirection.Value);
            }

            movedDistance = 0f;
        }

        public void MovePartyMembers() {
            if (_player.IsMoving.Value) {
                movedDistance += _player.WalkingSpeedUnitsPerSecond * Time.deltaTime;

                for (int i = 0; i < _partyFollowers.Length; i++) {
                    if (movedDistance >= MembersDistance * i) {
                        Actor targetActor = i == 0
                            ? _player
                            : _partyFollowers[i - 1];

                        _partyFollowers[i].AppendState(targetActor.GetActorState());
                    }

                    if (movedDistance >= MembersDistance * (i + 1)) {
                        _partyFollowers[i].NextState();
                    }
                }
            }

            if (!_player.IsMoving.Value && wasMovingLastFrame) {
                foreach (var follower in _partyFollowers) {
                    follower.SetIsMoving(false);
                }
            }

            wasMovingLastFrame = _player.IsMoving.Value;
        }
    }
}
