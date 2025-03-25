using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class DefendPlayerActionStrategy : PlayerActionStrategy<DefendPlayerAction> {
        public DefendPlayerActionStrategy(EncounterView view, EncounterModel model) : base(view, model) {

        }

        public override IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken, DefendPlayerAction[] actions) {
            foreach (var action in actions) {
                Model.PartyMembers.GetAtFixedId(action.CharacterOrderId).IsDefending = true;
            }

            yield break;
        }
    }
}
