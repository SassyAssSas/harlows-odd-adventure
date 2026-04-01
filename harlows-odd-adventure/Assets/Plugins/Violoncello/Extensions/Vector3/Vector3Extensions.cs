using UnityEngine;

namespace Violoncello.Extensions {
    public static class Vector3Extensions {
        public static Vector3 But(this Vector3 vector, float? x = null, float? y = null, float? z = null) {
            return new Vector3(x ?? vector.x, y ?? vector.y, z ?? vector.z);
        }

        public static Vector2 ToXZVector2(this Vector3 original) {
            return new Vector2(original.x, original.z);
        }

        public static Vector3 DivideBy(this Vector3 original, Vector3 other) {
            return new Vector3(original.x / other.x, original.y / other.y, original.z / other.z);
        }

        public static Vector3 RoundToNearestMultiple(this Vector3 vector, float multiple) {
            Vector3 result;

            result.x = Mathf.Abs(vector.x) + multiple / 2;
            result.x -= result.x % multiple;
            result.x *= vector.x > 0 ? 1 : -1;

            result.y = Mathf.Abs(vector.y) + multiple / 2;
            result.y -= result.y % multiple;
            result.y *= vector.y > 0 ? 1 : -1;

            result.z = Mathf.Abs(vector.z) + multiple / 2;
            result.z -= result.z % multiple;
            result.z *= vector.z > 0 ? 1 : -1;

            return result;
        }
    }
}
