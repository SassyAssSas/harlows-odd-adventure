using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class EffectPopupView : MonoBehaviour {
        [SerializeField]
        private Image[] _effectsViews;

        [SerializeField]
        private float _jumpTimeSeconds;

        [SerializeField]
        private float _fallTimeSeconds;

        [SerializeField]
        private float _disappearTimeSeconds;

        [SerializeField]
        private Sprite _noEffectIcon;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private int nextFreeViewId = 0;

        public IEnumerator<Routine> StackEffectRoutine(Sprite sprite, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(StackEffectInternalRoutine(sprite, cancellationToken));
        }

        public IEnumerator<Routine> StackNoEffectRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(StackEffectInternalRoutine(_noEffectIcon, cancellationToken));
        }

        private IEnumerator<Routine> StackEffectInternalRoutine(Sprite sprite, CancellationToken cancellationToken = default) {
            var viewId = nextFreeViewId;

            nextFreeViewId++;

            var elapsedTime = 0f;

            var startHeight = _effectsViews[viewId].rectTransform.anchoredPosition.y;
            var targetHeight = startHeight + 10f;

            _effectsViews[viewId].gameObject.SetActive(true);
            _effectsViews[viewId].sprite = sprite;
            _effectsViews[viewId].SetNativeSize();

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _jumpTimeSeconds != 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _jumpTimeSeconds)
                    : 1f;

                var t = Easing.OutSine(elapsedTime);
                var height = Mathf.Lerp(startHeight, targetHeight, t);

                _effectsViews[viewId].rectTransform.anchoredPosition = _effectsViews[viewId].rectTransform.anchoredPosition.But(y: height);

                yield return Routine.NextFrame();
            }

            elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _fallTimeSeconds != 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _fallTimeSeconds)
                    : 1f;

                var t = Easing.OutBounce(elapsedTime);
                var height = Mathf.Lerp(targetHeight, startHeight, t);

                _effectsViews[viewId].rectTransform.anchoredPosition = _effectsViews[viewId].rectTransform.anchoredPosition.But(y: height);

                yield return Routine.NextFrame();
            }

            nextFreeViewId++;
        }

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken = default) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _disappearTimeSeconds != 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _disappearTimeSeconds)
                    : 1f;

                CanvasGroup.alpha = 1f - elapsedTime;

                yield return Routine.NextFrame();
            }
        }

        public class Pool : MonoMemoryPool<Vector2, EffectPopupView> {
            protected override void Reinitialize(Vector2 position, EffectPopupView view) {
                view.RectTransform.anchoredPosition = position;
                view.CanvasGroup.alpha = 1f;
                view.nextFreeViewId = 0;

                foreach (var item in view._effectsViews) {
                    item.gameObject.SetActive(false);
                }
            }
        }
    }
}
