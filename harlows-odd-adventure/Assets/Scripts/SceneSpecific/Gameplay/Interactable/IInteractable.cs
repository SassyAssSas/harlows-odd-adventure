using System;
using System.Collections.Generic;
using System.Threading;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public interface IInteractable {
        public IEnumerator<Routine> PerformInteractionRoutine(Player player, CancellationToken cancellationToken = default);    
    }
}
