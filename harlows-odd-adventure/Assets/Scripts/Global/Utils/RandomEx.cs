using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow {
    public static class RandomEx {
        public static bool Boolean => Random.Range(0, 2) == 0;
        public static float Sign => Boolean ? 1f : -1f;
        public static float Angle => Random.Range(0f, 360f);
        public static Quaternion Rotation2D => Quaternion.Euler(0f, 0f, Angle);

        public static Vector2 GetPositionWithinBounds(Vector2 center, Vector2 size) {
            var extents = size / 2f;

            return center + new Vector2(Random.Range(-extents.x, extents.x), Random.Range(-extents.y, extents.y));
        }

        public static Vector2 GetPositionWithinBoundsColumns(Vector2 center, Vector2 size, int partsAmount, int partId) {
            var minX = center.x - size.x / 2f;
            var step = size.x / partsAmount;

            var x = minX + partId * step + Random.Range(0f, step);
            var y = Random.Range(center.y - size.y / 2f, center.y + size.y / 2f);

            return new Vector2(x, y);
        }

        public static Vector2 GetPositionWithinBoundsRows(Vector2 center, Vector2 size, int partsAmount, int partId) {
            var minY = center.y - size.y / 2f;
            var step = size.y / partsAmount;

            var x = Random.Range(center.x - size.x / 2f, center.x + size.x / 2f);
            var y = minY + partId * step + Random.Range(0f, step);
            
            return new Vector2(x, y);
        }

        public static bool Roll(float chance) {
            if (chance == 0) {
                return false;
            }

            return Random.value <= chance;
        }

        public static int[] ShuffledIds(int start, int count) {
            var ids = Enumerable.Range(start, count).ToArray();

            Shuffle(ids);

            return ids;
        }

        public static void Shuffle<T>(T[] list) {
            int n = list.Length;

            while (n > 1) {
                int k = Random.Range(0, n);
                n--;
                (list[n], list[k]) = (list[k], list[n]);
            }
        }

        public static int SelectIdExcept(int lengthExclusive, int exception) {
            if (lengthExclusive == 0) {
                throw new System.Exception("Length was 0.");
            }
            else if (lengthExclusive == 1) {
                return 0;
            }

            var id = Random.Range(0, lengthExclusive - 1);

            return id < exception
                ? id
                : id + 1;

        }
    }
}
