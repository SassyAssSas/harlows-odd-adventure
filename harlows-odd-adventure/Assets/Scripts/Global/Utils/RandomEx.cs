using UnityEngine;

namespace Violoncello.Harlow {
    public static class RandomEx {
        public static bool Boolean => Random.Range(0, 2) == 0;
        public static float Sign => Boolean ? 1f : -1f;
    }
}
