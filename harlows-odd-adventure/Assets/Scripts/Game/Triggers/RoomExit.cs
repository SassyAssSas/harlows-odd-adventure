using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class RoomExit : PixelPerfectMonobehaviour {
        [SerializeField]
        private Vector2 _playerRelativePosition;

        [SerializeField]
        private bool _keepPlayerX;

        [SerializeField]
        private bool _keepPlayerY;

        [field: SerializeField]
        public Room OwnRoom { get; private set; }

        [field: SerializeField]
        public Room TargetRoom { get; private set; }

        private RoomManager _roomManager;
        private Player _player;
        private PartyManager _partyManager;
        private CameraBehaviour _camera;
        private Cover _cover;
        private MapView _mapView;

        [Inject]
        private void Construct(RoomManager roomManager, Player player, PartyManager partyManager, CameraBehaviour camera, Cover cover, MapView mapView) {
            _roomManager = roomManager;
            _player = player;
            _partyManager = partyManager;
            _camera = camera;
            _cover = cover;
            _mapView = mapView;
        }

        public IEnumerator<Routine> PerformRoomSwitchRoutine() {
            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.25f));

            var targetPosition = GetPlayerTargetPosition(_player.RawPosition);

            _player.SetRawPosition(targetPosition);
            _partyManager.WarpToPlayer();

            var bounds = TargetRoom.Bounds.First(b => b.Contains(targetPosition));

            _camera.Bounds = bounds;
            _camera.FollowPlayer();

            _mapView.UpdatePosition();

            yield return Routine.WaitForSubroutine(_roomManager.SetActiveRoomRoutine(TargetRoom));
            yield return Routine.WaitForSubroutine(_cover.HideRoutine(0.25f));
        }

        private void OnValidate() {
            if (_keepPlayerX) {
                _keepPlayerY = false;
            }
            else if (_keepPlayerY) {
                _keepPlayerX = false;
            }
        }

        private void OnDrawGizmos() {
            var size = 0.2f;

            var playerTargetPosition = GetPlayerTargetPosition(transform.position);

            Gizmos.color = Color.magenta;

            Gizmos.DrawCube(playerTargetPosition, new Vector3(size, size, size));
            Gizmos.DrawLine(transform.position, playerTargetPosition);
        }

        public Vector3 GetPlayerTargetPosition(Vector2 playerCurrentPosition) {
            var fullTargetPosition = transform.position + (Vector3)_playerRelativePosition;

            var x = _keepPlayerX
                ? playerCurrentPosition.x
                : fullTargetPosition.x;

            var y = _keepPlayerY
                ? playerCurrentPosition.y
                : fullTargetPosition.y;

            return new(x, y);
        }
    }
}
