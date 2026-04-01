using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class EmptyInteraction : PixelPerfectMonobehaviour, IInteractable {
        public IEnumerator<Routine> PerformInteractionRoutine(Player player, CancellationToken cancellationToken = default) {
            // Since the closest interaction object is always prioritized
            // this can be used as an interaction wall that won't let the player interact with the object in front of it
            Debug.Log("Hit empty interaction!");
            yield break;
        }
    }
}
