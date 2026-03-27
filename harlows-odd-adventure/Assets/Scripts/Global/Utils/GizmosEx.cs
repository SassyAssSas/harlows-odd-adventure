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

        public static void DrawWireCubeWithRows(Vector2 position, Vector2 size, int rows) {
            DrawWireCubeWithRows(position, size, rows, Color.green, new Color(1f, 1f, 0f, 0.4f));
        }

        public static void DrawWireCubeWithRows(Vector2 position, Vector2 size, int rows, Color squareColor, Color linesColor) {
            Gizmos.color = linesColor;

            var minX = position.x - size.x / 2f;
            var maxX = position.x + size.x / 2f;
            var minY = position.y - size.y / 2f;

            var linesAmount = rows - 1;
            var step = size.y / rows;

            for (int i = 1; i <= linesAmount; i++) {
                var y = minY + step * i;
                Gizmos.DrawLine(new Vector2(minX, y), new Vector2(maxX, y));
            }

            Gizmos.color = squareColor;
            Gizmos.DrawWireCube(position, size);
        }

        public static void DrawWireCubeWithColumns(Vector2 position, Vector2 size, int columns) {
            DrawWireCubeWithColumns(position, size, columns, Color.green, new Color(1f, 1f, 0f, 0.4f));
        }

        public static void DrawWireCubeWithColumns(Vector2 position, Vector2 size, int columns, Color squareColor, Color linesColor) {
            Gizmos.color = linesColor;

            var minX = position.x - size.x / 2f;
            var minY = position.y - size.y / 2f;
            var maxY = position.y + size.y / 2f;

            var linesAmount = columns - 1;
            var step = size.x / columns;

            for (int i = 1; i <= linesAmount; i++) {
                var x = minX + step * i;
                Gizmos.DrawLine(new Vector2(x, minY), new Vector2(x, maxY));
            }

            Gizmos.color = squareColor;
            Gizmos.DrawWireCube(position, size);
        }
    }
}
