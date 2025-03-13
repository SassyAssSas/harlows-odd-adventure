using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class SkillPlayerActionStrategy : PlayerActionStrategy<SkillPlayerAction> {
        private SessionModel _sessionModel;

        public SkillPlayerActionStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel) : base(view, model) {
            _sessionModel = sessionModel;
        }

        public override IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken, SkillPlayerAction[] actions) {
            if (actions.Length == 0) {
                yield break;
            }

            foreach (var action in actions) {
                var character = _sessionModel.PartyMembers[action.CharacterId];
                var skill = character.Skills[action.SkillId];

                View.Textbox.Text.SetNarrationText($"{character.Name} uses\n" +
                                                   $"{skill.Name}");

                switch (skill) {
                    case EnemyTargetedSkill enemyTargetedSkill:

                        break;
                    case AllyTargetedSkill:


                        break;
                    default:
                        throw new NotImplementedException($"Unhandled skill type: {skill.GetType()}");
                }

                yield return Routine.WaitForSeconds(0.1f);

                View.Textbox.Text.Clear();
            }
        }

        private void DamageEnemy(int enemyOrderId, CharacterModel attacker, float accuracy, CancellationToken cancellationToken) {
            var enemyModel = Model.Enemies.GetAtOrderId(enemyOrderId);

            var damage = Mathf.RoundToInt((attacker.GetTotalAttack() + 10) * accuracy) - enemyModel.Defense;
            if (damage < 0) {
                damage = 0;
            }

            var startFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            enemyModel.Health = Mathf.Max(enemyModel.Health - damage, 0);

            var targetFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            if (!View.DamageViews.ContainsFixedId(enemyOrderId)) {
                View.SpawnDamageDisplayOnEnemyOrderId(enemyOrderId, startFilling, enemyOrderId);
            }

            if (accuracy == 0) {
                View.DamageViews.GetAtFixedId(enemyOrderId).StackMissValue(attacker.AssociatedColor, targetFilling);
            }
            else if (damage == 0) {
                View.DamageViews.GetAtFixedId(enemyOrderId).StackBlockedValue(attacker.AssociatedColor, targetFilling);
            }
            else {
                View.DamageViews.GetAtFixedId(enemyOrderId).StackDamageValue(damage, attacker.AssociatedColor, targetFilling);
            }
        }
    }
}
