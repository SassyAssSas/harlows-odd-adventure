using UnityEngine;

namespace Violoncello.Harlow {
    public static class GizmosEx {
        public static void DrawWireCircle(Vector3 center, float radius) {
            var points = new Vector3[36];
            var step = 360f / points.Length;

            for (int i = 0; i < points.Length; i++) {
                points[i] = center + Quaternion.Euler(0f, 0f, step * i) * new Vector3(0f, radius);
            }

            Gizmos.DrawLineStrip(new(points), true);
        }

        public static void DrawWireCircle(Vector3 center, float radius, int pointsAmount) {
            if (pointsAmount < 2) {
                return;
            }

            var points = new Vector3[pointsAmount];
            var step = 360f / points.Length;

            for (int i = 0; i < points.Length; i++) {
                points[i] = center + Quaternion.Euler(0f, 0f, step * i) * new Vector3(0f, radius);
            }

            Gizmos.DrawLineStrip(new(points), true);
        }

        public static void DrawMarker(Vector3 position) {
            Gizmos.DrawCube(position, new Vector2(0.25f, 0.25f));
        }
    }
}
