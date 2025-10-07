using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EnemyModel {
        private EnemyConfig _config;
        public EnemyConfig Config => _config;

        public string Name => _config.Name;
        public int MaxHealth => _config.MaxHealth;
        public int Defense => _config.Defense;
        public int MinAttack => _config.MinAttack;
        public int MaxAttack => _config.MaxAttack;
        public int ProjectileDamage => _config.ProjectileDamage;
        public Sprite Sprite => _config.Sprite;

        public int Health { get; set; }
        public int Level { get; set; }
        public StatusEffectList StatusEffects { get; private set; }

        public EnemyModel(EnemyConfig config, int level) {
            _config = config;
            Health = config.MaxHealth;
            Level = level;
            StatusEffects = new();
        }
    }
}
