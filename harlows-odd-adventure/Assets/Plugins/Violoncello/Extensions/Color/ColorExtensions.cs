using UnityEngine;

namespace Violoncello.Extensions {
    public static class ColorExtensions {
        public static Color But(this Color color, float? r = null, float? g = null, float? b = null, float? a = null) {
            return new Color(r ?? color.r, g ?? color.g, b ?? color.b, a ?? color.a);
        }
    }
}
