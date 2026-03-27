using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class EffectPopupGroupView : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private EffectPopupView[] _effectsViews;

        [SerializeField]
        private Sprite _noEffectIcon;

        [SerializeField]
        private Sprite _immuneIcon;

        [SerializeField]
        private Sprite _deflectedIcon;

        private int nextFreeViewId = 0;

        public IEnumerator<Routine> StackEffectRoutine(Sprite sprite, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(StackEffectInternalRoutine(sprite, cancellationToken));
        }

        public IEnumerator<Routine> StackNoEffectRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(StackEffectInternalRoutine(_noEffectIcon, cancellationToken));
        }

        public IEnumerator<Routine> StackImmuneRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(StackEffectInternalRoutine(_immuneIcon, cancellationToken));
        }

        public IEnumerator<Routine> StackDeflectedRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(StackEffectInternalRoutine(_deflectedIcon, cancellationToken));
        }

        private IEnumerator<Routine> StackEffectInternalRoutine(Sprite sprite, CancellationToken cancellationToken = default) {
            var viewId = nextFreeViewId;

            _effectsViews[viewId].gameObject.SetActive(true);
            _effectsViews[viewId].Sprite = sprite;

            yield return Routine.WaitForSubroutine(_effectsViews[viewId].AppearRoutine(cancellationToken));

            nextFreeViewId++;
        }

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken = default) {
            var awaiters = _effectsViews.Where(v => v.gameObject.activeInHierarchy)
                                        .Select(v => Routine.Run(v.DisappearRoutine(cancellationToken)))
                                        .ToArray();

            yield return Routine.WaitForAll(awaiters);

            nextFreeViewId = 0;
        }

        public class Pool : MonoMemoryPool<Vector2, EffectPopupGroupView> {
            protected override void Reinitialize(Vector2 position, EffectPopupGroupView view) {
                view._rectTransform.anchoredPosition = position;
                view._canvasGroup.alpha = 1f;
                view.nextFreeViewId = 0;

                foreach (var item in view._effectsViews) {
                    item.gameObject.SetActive(false);
                }
            }
        }
    }
}
