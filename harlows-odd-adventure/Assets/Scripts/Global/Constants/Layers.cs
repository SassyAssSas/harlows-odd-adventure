using UnityEngine;

namespace Violoncello.Harlow {
    public static class Layers {
        public const int Player = 3;
        public static readonly LayerMask PlayerLayerMask = 1 << Player;

        public const int Wall = 6;
        public static readonly LayerMask WallLayerMask = 1 << Wall;

        public const int InteractableWall = 7;
        public static readonly LayerMask InteractableWallLayerMask = 1 << InteractableWall;

        public const int Exit = 8;
        public static readonly LayerMask ExitLayerMask = 1 << Exit;

        public const int Bullet = 9;
        public static readonly LayerMask BulletLayerMask = 1 << Bullet;

        public const int CameraTrigger = 10;
        public static readonly LayerMask CameraTriggerLayerMask = 1 << CameraTrigger;

        public const int Interactable = 11;
        public static readonly LayerMask InteractableLayerMask = 1 << Interactable;

        public const int Trigger = 12;
        public static readonly LayerMask TriggerLayerMask = 1 << Trigger;
    }
}
