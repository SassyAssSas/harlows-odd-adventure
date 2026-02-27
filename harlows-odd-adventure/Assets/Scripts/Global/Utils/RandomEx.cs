using UnityEngine;

namespace Violoncello.Harlow {
    public static class RandomEx {
        public static bool Boolean => Random.Range(0, 2) == 0;
        public static float Sign => Boolean ? 1f : -1f;
        public static float Angle => Random.Range(0f, 360f);
        public static Quaternion Rotation2D => Quaternion.Euler(0f, 0f, Angle);

        public static Vector2 GetPositionWithinBounds(Vector2 boundsCenter, Vector2 boundsSize) {
            var extents = boundsSize / 2f;

            return boundsCenter + new Vector2(Random.Range(-extents.x, extents.x), Random.Range(-extents.y, extents.y));
        } 
    }
}
