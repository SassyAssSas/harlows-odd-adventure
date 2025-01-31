using UnityEngine;

namespace Violoncello.Bluename {
    public static class SoulColors {
        public static Color32 Determination => new Color32(255, 0, 0, 255);
        public static Color32 Perseverance => new Color32(213, 53, 217, 255);
        public static Color32 Patience => new Color32(0, 255, 255, 255);
        public static Color32 Bravery => new Color32(252, 166, 0, 255);
        public static Color32 Integrity => new Color32(0, 0, 255, 255);
        public static Color32 Kindness => new Color32(0, 192, 0, 255);
        public static Color32 Justice => new Color32(255, 255, 0, 255);
        public static Color32 Monster => new Color32(255, 255, 255, 255);

        public static Color32 FromSoulType(SoulType soulType) {
            return soulType switch {
                SoulType.Determination => Determination,
                SoulType.Perseverance  => Perseverance,
                SoulType.Patience      => Patience,
                SoulType.Bravery       => Bravery,
                SoulType.Integrity     => Integrity,
                SoulType.Kindness      => Kindness,
                SoulType.Justice       => Justice,
                SoulType.Monster       => Monster,
                _ => throw new System.NotImplementedException()
            };
        }
    }
}
