using UnityEngine;

namespace Violoncello.Bluename {
    public class RoomExit : PixelPerfectMonobehaviour {
        [SerializeField]
        private Vector2 _playerRelativePosition;

        [field: SerializeField]
        public Room OwnRoom { get; private set; }

        [field: SerializeField]
        public Room TargetRoom { get; private set; }

        public Vector3 GetPlayerTargetPosition() {
            return transform.position + (Vector3)_playerRelativePosition;
        }

        private void OnDrawGizmos() {
            var size = 0.2f;

            var playerTargetPosition = GetPlayerTargetPosition();

            Gizmos.color = Color.magenta;

            Gizmos.DrawCube(playerTargetPosition, new Vector3(size, size, size));
            Gizmos.DrawLine(transform.position, playerTargetPosition);
        }
    }
}
