using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    public interface IInteractable {
        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default);    
    }
}
