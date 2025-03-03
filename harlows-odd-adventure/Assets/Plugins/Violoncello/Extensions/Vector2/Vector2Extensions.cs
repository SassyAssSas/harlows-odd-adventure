using UnityEngine;

namespace Violoncello.Extensions {
    public static class Vector2Extensions {
        public static void Set(ref this Vector2 vector, float? x = null, float? y = null) {
            if (x is float unboxedX) {
                vector.x = unboxedX;
            }

            if (y is float unboxedY) {
                vector.y = unboxedY;
            }
        }

        public static Vector2 But(this Vector2 vector, float? x = null, float? y = null) {
            return new Vector2(x ?? vector.x, y ?? vector.y);
        }

        public static Vector3 ToXZYVector3(this Vector2 original) {
            return new Vector3(original.x, 0f, original.y);
        }

        public static Vector2 RoundToNearestMultiple(this Vector2 vector, float multiple) {
            Vector2 result;

            result.x = Mathf.Abs(vector.x) + multiple / 2;
            result.x -= result.x % multiple;
            result.x *= vector.x > 0 ? 1 : -1;

            result.y = Mathf.Abs(vector.y) + multiple / 2;
            result.y -= result.y % multiple;
            result.y *= vector.y > 0 ? 1 : -1;

            return result;
        }
    }
}
