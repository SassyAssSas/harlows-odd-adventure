using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class RoomBoundsDrawer : MonoBehaviour {
        [SerializeField]
        private Room _room;

        private void OnDrawGizmos() {
            if (_room == null || _room.Bounds == null) {
                return;
            }

            foreach (var item in _room.Bounds) {
                Gizmos.DrawWireCube(item.center, item.size);
            }
        }
    }
}
