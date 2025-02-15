using UnityEngine;
using Violoncello.Bluename.Encounters;

namespace Violoncello.Bluename {
    public readonly struct ReticleQueueSettings {
        public readonly int Amount { get; }
        public readonly int RowOrderId { get; }
        public readonly int TotalRowsAmount { get; }
        public readonly float FirstSpawnDelaySeconds { get; }
        public readonly float SpawnDelaySeconds { get; }
        public readonly ReticleSpawnSide SpawnSide;
        public readonly Color Color { get; }

        public ReticleQueueSettings(
            int amount,
            int rowOrderId,
            int totalRowsAmount,
            float firstSpawnDelaySeconds,
            float spawnDelaySeconds,
            ReticleSpawnSide spawnSide,
            Color color
        ) {
            Amount = amount;
            RowOrderId = rowOrderId;
            TotalRowsAmount = totalRowsAmount;
            FirstSpawnDelaySeconds = firstSpawnDelaySeconds;
            SpawnDelaySeconds = spawnDelaySeconds;
            SpawnSide = spawnSide;
            Color = color;
        }
    }
}
