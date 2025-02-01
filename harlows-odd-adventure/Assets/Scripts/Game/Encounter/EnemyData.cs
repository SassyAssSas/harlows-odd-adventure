using UnityEngine;

namespace Violoncello.Bluename {
    public class EnemyData {
        private Enemy _config;

        public string Name => _config.Name;
        public int MaxHealth => _config.MaxHealth;
        public Sprite Sprite => _config.Sprite;

        private int _health;
        public int Health {
            get => _health;
            set => _health = Mathf.Clamp(_health, 0, MaxHealth);
        }

        public EnemyData(Enemy config) {
            _config = config;
            Health = config.MaxHealth;
        }
    }
}
