using UnityEngine;

namespace Violoncello.Harlow
{
    public static class BoundsExtensions {
        /// <summary>
        /// Returns a random position within bounds
        /// </summary>
        /// <returns></returns>
        public static Vector2 RandomPosition(this Bounds bounds) {
            return bounds.center + new Vector3(Random.Range(-bounds.extents.x, bounds.extents.x), Random.Range(-bounds.extents.y, bounds.extents.y));
        }
    }
}
