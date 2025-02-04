using UnityEngine;

namespace Violoncello.Bluename {
    public class RoomExit : MonoBehaviour {
        [SerializeField]
        private Vector2 _playerTargetPosition;

        [SerializeField]
        private Vector2 _cameraTargetPosition;

        [field: SerializeField]
        public Room OwnRoom { get; private set; }

        [field: SerializeField]
        public Room TargetRoom { get; private set; }

        public Vector3 GetPlayerTargetPosition() {
            return (Vector3)_playerTargetPosition;
        }

        public Vector3 GetCameraTargetPosition() {
            return (Vector3)_cameraTargetPosition;
        }

        private void OnDrawGizmos() {
            var size = 0.2f;
            var cameraTargetPosition = (Vector3)_cameraTargetPosition;

            Gizmos.color = Color.yellow;

            Gizmos.DrawCube(cameraTargetPosition, new Vector3(size, size, size));
            Gizmos.DrawLine(transform.position, cameraTargetPosition);

            var playerTargetPosition = (Vector3)_playerTargetPosition;

            Gizmos.color = Color.magenta;

            Gizmos.DrawCube(playerTargetPosition, new Vector3(size, size, size));
            Gizmos.DrawLine(transform.position, playerTargetPosition);
        }
    }
}
