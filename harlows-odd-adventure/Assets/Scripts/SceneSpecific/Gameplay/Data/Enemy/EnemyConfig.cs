using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New Enemy", menuName = "Project/Encounters/Enemy")]
    public class EnemyConfig : ScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string ShortName { get; private set; }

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

        [field: SerializeField]
        public Vector2Int EffectIconsOffset { get; private set; }

        [field: Header("Reduce Rewards")]
        [field: SerializeField]
        public int ReduceRewardsAtLevel { get; private set; }

        [field: SerializeField]
        public ConditionRange ReduceRewardsConditionRange { get; private set; }

        [field: Header("GOLD")]
        [field: Header("Regular Gold Reward")]
        [field: SerializeField, Min(0)]
        public int MinGoldReward { get; private set; }

        [field: SerializeField, Min(0)]
        public int MaxGoldReward { get; private set; }

        [field: Header("Reduced Gold Reward")]
        [field: SerializeField, Min(0)]
        public int MinReducedGoldReward { get; private set; }

        [field: SerializeField, Min(0)]
        public int MaxReducedGoldReward { get; private set; }

        [field: Header("EXPERIENCE")]
        [field: Header("Regular Experience Reward")]
        [field: SerializeField]
        public int MinExperienceReward { get; private set; }

        [field: SerializeField]
        public int MaxExperienceReward { get; private set; }

        [field: Header("Reduced Experience Reward")]
        [field: SerializeField]
        public int MinReducedExperienceReward { get; private set; }

        [field: SerializeField]
        public int MaxReducedExperienceReward { get; private set; }

        [field: SerializeField]
        public AttackStrategy[] Attacks { get; private set; }

        [field: SerializeField]
        public EnemySkill[] Skills { get; private set; }

        [field: SerializeField]
        public Skill[] ImmuneToSkills { get; private set; }

        private void OnValidate() {
            ImmuneToSkills ??= Array.Empty<Skill>();
            Attacks ??= Array.Empty<AttackStrategy>();
            Skills ??= Array.Empty<EnemySkill>();
        }

        public enum ConditionRange {
            All = 0,
            Any
        }
    }
}
