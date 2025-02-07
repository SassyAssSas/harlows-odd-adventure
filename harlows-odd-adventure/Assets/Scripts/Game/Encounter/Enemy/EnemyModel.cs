using UnityEngine;

namespace Violoncello.Bluename {
    public class EnemyModel {
        private Enemy _config;

        public string Name => _config.Name;
        public int MaxHealth => _config.MaxHealth;
        public Sprite Sprite => _config.Sprite;

        private int _health;
        public int Health {
            get => _health;
            set => _health = value;
        }

        public EnemyModel(Enemy config) {
            _config = config;
            Health = config.MaxHealth;
        }
    }
}
