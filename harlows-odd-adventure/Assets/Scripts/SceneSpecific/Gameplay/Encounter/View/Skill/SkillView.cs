using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(Animator), typeof(RectTransform))]
    public class SkillView : MonoBehaviour {
        [SerializeField, GetComponent]
        private Animator _animator;

        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        private string _animationName;

        public IEnumerator<Routine> PlayRoutine(CancellationToken cancellationToken) {
            _animator.Play(_animationName);

            yield return Routine.NextFrame();
            yield return Routine.NextFrame();
            yield return Routine.WaitForSecondsRealtime(_animator.GetCurrentAnimatorClipInfo(0)[0].clip.length);
        }

        public class Pool : MonoMemoryPool<Vector2, string, SkillView> {
            protected override void Reinitialize(Vector2 position, string animationName, SkillView view) {
                view._animationName = animationName;
                view._rectTransform.position = position;
            }
        }
    }
}
