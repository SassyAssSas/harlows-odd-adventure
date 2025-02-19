using UnityEngine;

namespace Violoncello.Bluename {
    public static class Layers {
        public const int WallLayer = 6;
        public static readonly LayerMask WallLayerMask = 1 << WallLayer;

        public const int InteractableLayer = 7;
        public static readonly LayerMask InteractableLayerMask = 1 << InteractableLayer;

        public const int Exit = 8;
        public static readonly LayerMask ExitLayerMask = 1 << Exit;

        public const int Bullet = 9;
        public static readonly LayerMask BulletLayerMask = 1 << Bullet;

        public const int Trigger = 10;
        public static readonly LayerMask TriggerLayerMask = 1 << Trigger;
    }
}
