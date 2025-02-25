using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [Serializable]
    public struct StatusEffect {
        [field: SerializeField]
        public EffectType Effect { get; set; }

        [field: SerializeField]
        public int TurnsLeft { get; set; }

        public StatusEffect(EffectType effect, int turnsLeft) {
            Effect = effect;
            TurnsLeft = turnsLeft;
        }

        public enum EffectType {
            None = 0,
            KnockedOut = 1
        }
    }
}
