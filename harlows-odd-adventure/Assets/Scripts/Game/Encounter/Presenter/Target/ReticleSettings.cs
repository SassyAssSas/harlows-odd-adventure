using UnityEngine;

namespace Violoncello.Bluename {
    public readonly struct ReticleSettings {
        public readonly float SpawnDelaySeconds { get; }
        public readonly int Amount { get; }
        public readonly Color Color { get; }

        public ReticleSettings(int spawnDelaySeconds, int amount, Color color) {
            SpawnDelaySeconds = spawnDelaySeconds;
            Amount = amount;
            Color = color;
        }
    }
}
