using System;

namespace Violoncello.Harlow.Gameplay {
    [Flags]
    public enum Effect {
        None = 0,
        SkipTurn = 1,
        Damage = 2,
        HarlowBait = 4,
        DefenseUp = 8,
        AttackUp = 16,
        DefenseDown = 32,
        AttackDown = 64,
        Blind = 128,
        HarlowCover = 256,
        Bleeding = 512,
        HealAura = 1024,
        Poisoned = 2048,
        Paralyzed = 4096
    }
}
