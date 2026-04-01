using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New DefaultEncounterStrategy", menuName = "Project/Encounters/Default Strategy")]
    public class DefaultEncounterStrategy : EncounterStrategy {
        [SerializeField]
        private List<Enemy> _enemies = new();

        private int nextSkillUserFixedId;
        private int nextSkillId;

        protected override void Initialize() {
            nextSkillUserFixedId = -1;
            nextSkillId = -1;
        }

        public override EnemyActions GetEnemyActions() {
            var actions = new EnemyActions();

            var activeEnemiesFixedIds = Model.GetActiveEnemiesFixedIds();
            var alivePartyMembersIds = Model.GetAlivePartyMembersIds();

            if (!activeEnemiesFixedIds.Contains(nextSkillUserFixedId)) {
                var activeEnemiesWithSkillsFixedIds = Model.GetActiveEnemiesFixedIds()  
                                                           .Where(i => Model.Enemies.GetAtFixedId(i).HasSkills())
                                                           .ToArray();

                if (activeEnemiesWithSkillsFixedIds.Length != 0) {
                    nextSkillUserFixedId = activeEnemiesWithSkillsFixedIds[Random.Range(0, activeEnemiesWithSkillsFixedIds.Length)];
                    nextSkillId = Random.Range(0, Model.Enemies.GetAtFixedId(nextSkillUserFixedId).Skills.Length);
                }
            }

            foreach (var enemyFixedId in activeEnemiesFixedIds) {
                var enemyModel = Model.Enemies.GetAtFixedId(enemyFixedId);

                if (enemyFixedId == nextSkillUserFixedId && enemyModel.Skills[nextSkillId].Cost <= Model.EnemySkillPoints) {
                    Model.EnemySkillPoints = 0; // It's like this on purpose so they can't spam skills after being knocked out

                    var strategy = enemyModel.Skills[nextSkillId].CreateEnemySkillStrategy();
                    strategy.Initialize(View, Model, SessionModel, enemyModel, AudioPlayer);

                    actions.SkillActions.Add(new SkillEnemyAction(0, strategy));
                }
                else {
                    var characterId = enemyModel.StatusEffects.HasEffect(Effect.HarlowBait)
                            ? 0
                            : alivePartyMembersIds[Random.Range(0, alivePartyMembersIds.Count)];

                    if (Model.PartyMembers[characterId].StatusEffects.HasEffect(Effect.HarlowCover)) {
                        characterId = 0;
                    }

                    actions.FightActions.Add(new(enemyFixedId, characterId));
                }  
            }

            return actions;
        }

        public override IReadOnlyList<Enemy> GetEnemies() {
            return _enemies;
        }
    }
}
