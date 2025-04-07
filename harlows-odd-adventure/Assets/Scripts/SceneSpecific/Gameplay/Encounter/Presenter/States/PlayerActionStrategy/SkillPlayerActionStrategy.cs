using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;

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
                var character = _sessionModel.PartyMembers[action.CharacterOrderId];
                var skill = action.SkillStrategy.GetSkill();

                View.Textbox.Text.SetNarrationText($"* {character.Name} uses {skill.Name}!", true);

                yield return Routine.WaitForSubroutine(action.SkillStrategy.PerformSkillRoutine(cancellationToken));

                UpdateStatusEffects();

                yield return Routine.WaitForSeconds(0.1f);

                View.Textbox.Text.Clear();

                yield return Routine.WaitForSeconds(0.1f);
            }
        }

        private void UpdateStatusEffects() {
            foreach (var enemy in Model.Enemies) {
                enemy.Item.StatusEffects.SkipTurn();

                View.EffectIconViews.GetAtOrderId(enemy.OrderId)
                                    .Reinitialize(enemy.Item.StatusEffects);
            }
        }
    }
}
