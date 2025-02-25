using System.Collections.Generic;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator), typeof(CanvasGroup))]
    public class SoulFlee : MonoBehaviour {
        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        public IEnumerator<Routine> AnimateRoutine() {
            CanvasGroup.alpha = 1f;

            Animator.Play("flee");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(Animator.GetCurrentAnimatorClipInfo(0).Length);

            CanvasGroup.alpha = 0f;
        }
    }
}
