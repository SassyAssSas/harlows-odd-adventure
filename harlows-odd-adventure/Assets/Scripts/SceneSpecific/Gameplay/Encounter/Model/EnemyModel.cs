using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EnemyModel {
        public EnemyConfig Config { get; }

        public string Name => Config.Name;
        public string ShortName => Config.ShortName;
        public int MaxHealth => Config.MaxHealth;
        public int Defense => Config.Defense;
        public int MinAttack => Config.MinAttack;
        public int MaxAttack => Config.MaxAttack;
        public int ProjectileDamage => Config.ProjectileDamage;
        public Sprite Sprite => Config.Sprite;
        public EnemySkill[] Skills => Config.Skills;

        public int Health { get; set; }
        public int Level { get; set; }
        public StatusEffectList StatusEffects { get; private set; }
        public int Priority { get; private set; }
        public AttackTable Attacks { get; private set; }

        /// <summary>
        /// Restores all health.
        /// </summary>
        public void Heal() {
            Health = MaxHealth;
        }

        public bool HasSkills() {
            return Skills?.Length > 0;
        }

        public bool IsImmuneToSkill(Skill skill) {
            return Config.ImmuneToSkills.Contains(skill);
        }

        public EnemyModel(EnemyConfig config, int priority, int level) {
            Config = config;
            Health = config.MaxHealth;
            Level = level;
            StatusEffects = new();
            Priority = priority;
            Attacks = new AttackTable(config.Attacks);
        }

        public class AttackTable {
            public bool HasAttacks { get; }

            private readonly AttackChancePair[] attackChancePairs;
            private readonly float cost;

            private int lastPickedPairIndex;

            public AttackTable(AttackStrategy[] attacks) {
                attackChancePairs = new AttackChancePair[attacks.Length];
                cost = 0.8f / attackChancePairs.Length;

                for (int i = 0; i < attackChancePairs.Length; i++) {
                    attackChancePairs[i] = new AttackChancePair(attacks[i], 1f / attackChancePairs.Length);
                }

                HasAttacks = attackChancePairs.Length != 0;

                lastPickedPairIndex = -1;
            }

            public AttackStrategy Pick() {
                if (attackChancePairs.Length == 0) {
                    return null;
                }

                if (attackChancePairs.Length == 1) {
                    return attackChancePairs[0].Attack;
                }

                // Withdrawing the cost from the picked attack chance and sharing it evenly between the other attacks
                var index = SelectPairIndex();
                var costFractionBase = attackChancePairs[index].Chance;
                var costFraction = costFractionBase / (attackChancePairs.Length - 1);

                attackChancePairs[index].Chance -= costFractionBase;

                for (int i = 0; i < attackChancePairs.Length; i++) {
                    if (i == index) {
                        continue;
                    }

                    attackChancePairs[i].Chance += costFraction;
                }

                lastPickedPairIndex = index;

                return attackChancePairs[index].Attack;
            }

            private int SelectPairIndex() {
                var value = Random.value;
                var sum = 0f;

                for (int i = 0; i < attackChancePairs.Length - 1; i++) {
                    var pair = attackChancePairs[i];

                    if (pair.Chance == 0) {
                        continue;
                    }

                    sum += pair.Chance;

                    if (value <= sum) {
                        return i;
                    }
                }

                return attackChancePairs.Length - 1;
            }

            public void Log() {
                var text = $"Last Picked attack: {attackChancePairs[lastPickedPairIndex].Attack.name}\n\n";

                for (int i = 0; i < attackChancePairs.Length; i++) {
                    var pair = attackChancePairs[i];

                    text += $"{pair.Attack.name} => {pair.Chance}\n";
                }

                text += $"\nSUM = {attackChancePairs.Select(p => p.Chance).Sum()}";

                Debug.Log(text);
            }
            
            private class AttackChancePair {
                public AttackStrategy Attack { get; }
                public float Chance { get; set; }

                public AttackChancePair(AttackStrategy attack, float chance) {
                    Attack = attack;
                    Chance = chance;
                }
            }
        }
    }
}
