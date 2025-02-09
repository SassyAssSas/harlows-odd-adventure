using UnityEngine;

namespace Violoncello.Bluename.Encounters {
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

        private int _health;
        public int Health {
            get => _health;
            set => _health = value;
        }

        public EnemyModel(EnemyConfig config) {
            _config = config;
            Health = config.MaxHealth;
        }
    }
}
