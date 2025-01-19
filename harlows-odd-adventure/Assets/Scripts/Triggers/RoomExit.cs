using UnityEngine;

namespace Violoncello.Bluename {
    public class RoomExit : MonoBehaviour {
        [SerializeField]
        private Vector2 _playerTargetPositionRelative;

        [SerializeField]
        private Vector2 _cameraTargetPositionRelative;

        [field: SerializeField]
        public GameObject OwnRoom { get; private set; }

        [field: SerializeField]
        public GameObject TargetRoom { get; private set; }

        public Vector3 GetPlayerTargetPosition() {
            return transform.position + (Vector3)_playerTargetPositionRelative;
        }

        public Vector3 GetCameraTargetPosition() {
            return transform.position + (Vector3)_cameraTargetPositionRelative;
        }

        private void OnDrawGizmos() {
            var size = 0.2f;
            var cameraTargetPosition = transform.position + (Vector3)_cameraTargetPositionRelative;

            Gizmos.color = Color.yellow;

            Gizmos.DrawCube(cameraTargetPosition, new Vector3(size, size, size));
            Gizmos.DrawLine(transform.position, cameraTargetPosition);

            var playerTargetPosition = transform.position + (Vector3)_playerTargetPositionRelative;

            Gizmos.color = Color.magenta;

            Gizmos.DrawCube(playerTargetPosition, new Vector3(size, size, size));
            Gizmos.DrawLine(transform.position, playerTargetPosition);
        }
    }
}
