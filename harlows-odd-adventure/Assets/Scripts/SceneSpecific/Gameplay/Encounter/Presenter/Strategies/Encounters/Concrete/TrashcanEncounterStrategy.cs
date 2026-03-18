using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "New TrashcanEncounterStrategy", menuName = "Project/Encounters/Trashcan Strategy")]
    public class TrashcanEncounterStrategy : EncounterStrategy {
        [SerializeField]
        private Enemy _trashcan;

        [SerializeField]
        private EnemySkill _poisonSkill;

        public override IReadOnlyList<Enemy> GetEnemies() {
            return new List<Enemy>() { _trashcan };
        }

        public override EnemyActions GetEnemyActions() {
            var actions = new EnemyActions();

            var activeEnemiesFixedIds = Model.GetActiveEnemiesFixedIds();

            if (activeEnemiesFixedIds.Contains(0)) {
                var strategy = _poisonSkill.CreateEnemySkillStrategy();
                strategy.Initialize(View, Model, SessionModel, Model.Enemies.GetAtFixedId(0), AudioPlayer);

                actions.SkillActions.Add(new SkillEnemyAction(0, strategy));
            }

            return actions;
        }
    }
}
