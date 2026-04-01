using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator), typeof(CanvasGroup))]
    public class SoulFlee : MonoBehaviour {
        [SerializeField, GetComponent]
        private Animator _animator;

        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        public IEnumerator<Routine> AnimateRoutine(CancellationToken cancellatioToken) {
            _canvasGroup.alpha = 1f;

            _animator.Play("flee");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(_animator.GetCurrentAnimatorClipInfo(0)[0].clip.length, cancellatioToken);

            _canvasGroup.alpha = 0f;
        }
    }
}
