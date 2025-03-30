using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public interface ITrigger {
        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default);
    }
}
