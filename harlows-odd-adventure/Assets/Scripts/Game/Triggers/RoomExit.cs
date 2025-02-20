using UnityEngine;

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
