using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class StatusEffect {
        public StatusEffectConfig Config { get; private set; }
        public int TurnsLeft { get; set; }

        public StatusEffect(StatusEffectConfig config, int turns) {
            Config = config;
            TurnsLeft = turns;
        }
    }
}
