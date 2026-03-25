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
                View.Textbox.Text.SetNarrationText(action.SkillStrategy.GetActionText(), true);

                yield return Routine.WaitForSubroutine(action.SkillStrategy.PerformSkillRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(0.1f);

                View.Textbox.Text.Clear();

                yield return Routine.WaitForSeconds(0.1f);
            }
        }
    }
}
