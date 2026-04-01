using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class GasterEncounterStrategy : EncounterStrategy {
        [SerializeField]
        private Enemy _gaster;

        [SerializeField]
        private Enemy[] _cones;

        [SerializeField]
        private EnemySkill _healSkill;

        public override IReadOnlyList<Enemy> GetEnemies() {
            var enemies = new List<Enemy>() { _gaster };
            enemies.AddRange(_cones);

            return enemies;
        }

        public override EnemyActions GetEnemyActions() {
            var actions = new EnemyActions();

            var alivePartyMembersIds = Model.GetAlivePartyMembersIds();
            var activeEnemiesFixedIds = Model.GetActiveEnemiesFixedIds();

            if (activeEnemiesFixedIds.Count > 1 && Model.Enemies.TryGetAtFixedId(0, out EnemyModel gaster) && gaster.Health / gaster.MaxHealth < 0.9f) {
                Model.EnemySkillPoints -= _healSkill.Cost;

                var orderId = Random.Range(1, activeEnemiesFixedIds.Count);
                var skillUserFixedId = activeEnemiesFixedIds[orderId];

                var skillStrategy = _healSkill.CreateEnemySkillStrategy();
                skillStrategy.Initialize(View, Model, SessionModel, Model.Enemies.GetAtFixedId(skillUserFixedId), AudioPlayer);

                actions.SkillActions.Add(new SkillEnemyAction(skillUserFixedId, skillStrategy));

                activeEnemiesFixedIds.RemoveAt(orderId);

                actions.FightActions.AddRange(GetFightActionsForEnemies(alivePartyMembersIds, activeEnemiesFixedIds));

            }
            else {
                actions.FightActions.AddRange(GetFightActionsForEnemies(alivePartyMembersIds, activeEnemiesFixedIds));    
            }

            return actions;
        }

        private List<FightEnemyAction> GetFightActionsForEnemies(IList<int> partyMembersIds, IList<int> enemiesFixedIds) {
            var actions = new List<FightEnemyAction>();

            foreach (var enemyFixedId in enemiesFixedIds) {
                actions.Add(GetFightActionForEnemy(partyMembersIds, enemyFixedId));
            }

            return actions;
        }

        private FightEnemyAction GetFightActionForEnemy(IList<int> partyMembersIds, int enemyFixedId) {
            var enemyModel = Model.Enemies.GetAtFixedId(enemyFixedId);

            var partyMemberId = enemyModel.StatusEffects.HasEffect(Effect.HarlowBait)
                    ? 0
                    : partyMembersIds[Random.Range(0, partyMembersIds.Count)];

            if (Model.PartyMembers[partyMemberId].StatusEffects.HasEffect(Effect.HarlowCover)) {
                partyMemberId = 0;
            }

            return new FightEnemyAction(enemyFixedId, partyMemberId);
        }
    }
}
