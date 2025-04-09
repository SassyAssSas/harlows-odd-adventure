using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(Animator), typeof(RectTransform))]
    public class SkillView : MonoBehaviour {
        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private string _animationName;

        public IEnumerator<Routine> PlayRoutine(CancellationToken cancellationToken) {
            Animator.Play(_animationName);

            yield return Routine.NextFrame();
            yield return Routine.NextFrame();
            yield return Routine.WaitForSecondsRealtime(Animator.GetCurrentAnimatorClipInfo(0)[0].clip.length);
        }

        public class Pool : MonoMemoryPool<Vector2, string, SkillView> {
            protected override void Reinitialize(Vector2 position, string animationName, SkillView view) {
                view._animationName = animationName;
                view.RectTransform.position = position;
            }
        }
    }
}
