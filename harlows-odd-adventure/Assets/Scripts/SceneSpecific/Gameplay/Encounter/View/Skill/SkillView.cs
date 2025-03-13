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

        private SkillViewStrategy _strategy;

        public IEnumerator<Routine> PlayRoutine(CancellationToken cancellationToken) {
            return _strategy.PlayRoutine(Animator, cancellationToken);
        }

        public class Pool : MonoMemoryPool<Vector2, SkillViewStrategy, SkillView> {
            protected override void Reinitialize(Vector2 position, SkillViewStrategy strategy, SkillView view) {
                view._strategy = strategy;
                view.RectTransform.position = position;
            }
        }
    }
}
