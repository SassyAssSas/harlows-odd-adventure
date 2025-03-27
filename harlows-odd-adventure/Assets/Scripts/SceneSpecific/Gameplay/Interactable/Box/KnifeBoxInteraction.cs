using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class KnifeBoxInteraction : BoxInteraction {
        protected override void OnOpened() {
            SessionModel.WasKnifeBoxOpened = true;
        }
    }
}
