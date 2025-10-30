using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New Enemy", menuName = "Project/Enemy")]
    public class EnemyConfig : ScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public int MaxHealth { get; private set; }

        [field: SerializeField]
        public int Defense { get; private set; }

        [field: SerializeField]
        public int MinAttack { get; private set; }

        [field: SerializeField]
        public int MaxAttack { get; private set; }

        [field: SerializeField]
        public int ProjectileDamage { get; private set; }

        [field: SerializeField]
        public Sprite Sprite { get; private set; }

        [field: SerializeField, Min(0)]
        public int MinGoldReward { get; private set; }

        [field: SerializeField, Min(0)]
        public int MaxGoldReward { get; private set; }

        [field: SerializeField]
        public int Experience { get; private set; }
    }
}
