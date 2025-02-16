using System;
using UnityEngine;
using Violoncello.Bluename.Encounters;

namespace Violoncello.Bluename {
    public readonly struct ReticleQueueSettings {
        public readonly int Amount { get; }
        public readonly int RowOrderId { get; }
        public readonly int TotalRowsAmount { get; }
        public readonly float FirstSpawnDelaySeconds { get; }
        public readonly float SpawnDelaySeconds { get; }
        public readonly ReticleSpawnSide SpawnSide { get; }
        public readonly Color Color { get; }
        public readonly string HitSoundName { get; }

        public ReticleQueueSettings(
            int amount,
            int rowOrderId,
            int totalRowsAmount,
            float firstSpawnDelaySeconds,
            float spawnDelaySeconds,
            ReticleSpawnSide spawnSide,
            Color color,
            string hitSoundName
        ) {
            Amount = amount;
            RowOrderId = rowOrderId;
            TotalRowsAmount = totalRowsAmount;
            FirstSpawnDelaySeconds = firstSpawnDelaySeconds;
            SpawnDelaySeconds = spawnDelaySeconds;
            SpawnSide = spawnSide;
            Color = color;
            HitSoundName = hitSoundName;
        }
    }
}
