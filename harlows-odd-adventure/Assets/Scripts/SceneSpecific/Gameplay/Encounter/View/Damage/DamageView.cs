using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class DamageView : MonoBehaviour {
        [SerializeField]
        private BarDisplay _healthBarView;

        [SerializeField]
        private TextMeshProUGUI[] _valueViews;

        [Header("Bar")]
        [SerializeField]
        private float _barSlideAnimationTimeSeconds = 1.5f;

        [Header("Value")]
        [SerializeField]
        private float _valueJumpAnimationTimeSeconds = 2f;

        [SerializeField]
        private float _valueFallAnimationTimeSeconds = 2f;

        [SerializeField]
        private float _valueJumpAnimationHeight = 20f;

        [SerializeField]
        private float _disappearTimeSeconds = 0.5f;

        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);


        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private CancellationTokenSource cts;

        private int nextFreeId;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public void StackMissValue(Color color, float targetFilling) {
            Routine.Run(AnimateValueJumpRoutine("miss", color, nextFreeId));

            nextFreeId++;
        }

        public void StackBlockedValue(Color color, float targetFilling) {
            Routine.Run(AnimateValueJumpRoutine("blocked", color, nextFreeId));

            nextFreeId++;
        }

        public void StackDamageValue(int damage, Color color, float targetFilling) {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            Routine.Run(AnimateBarSlideRoutine(targetFilling, cts.Token));
            Routine.Run(AnimateValueJumpRoutine(damage.ToString(), color, nextFreeId));

            nextFreeId++;
        }

        private IEnumerator<Routine> AnimateBarSlideRoutine(float targetFilling, CancellationToken cancellationToken) {
            var elapsedTime = 0f;
            var startFilling = _healthBarView.FillingPercentage;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _barSlideAnimationTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _barSlideAnimationTimeSeconds)
                    : 1f;

                var t = Mathf.Clamp01(Easing.OutExpo(elapsedTime) + 0.015f); // man

                _healthBarView.FillingPercentage = Mathf.Lerp(startFilling, targetFilling, t); 

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateValueJumpRoutine(string value, Color color, int viewId, CancellationToken cancellationToken = default) {
            _valueViews[viewId].gameObject.SetActive(true);
            _valueViews[viewId].text = value;
            _valueViews[viewId].color = color;

            var elapsedTime = 0f;

            var startY = 21 + viewId * 24;
            var targetY = startY + _valueJumpAnimationHeight;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _valueJumpAnimationTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _valueJumpAnimationTimeSeconds)
                    : 1f;

                var t = Easing.OutSine(elapsedTime);
                var y = Mathf.Lerp(startY, targetY, t);

                _valueViews[viewId].rectTransform.anchoredPosition = _valueViews[viewId].rectTransform.anchoredPosition.But(y: y);

                yield return Routine.NextFrame();
            }

            elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _valueFallAnimationTimeSeconds > 0
                   ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _valueFallAnimationTimeSeconds)
                   : 1f;

                var t = Easing.OutBounce(elapsedTime);
                var y = Mathf.Lerp(targetY, startY, t);

                _valueViews[viewId].rectTransform.anchoredPosition = _valueViews[viewId].rectTransform.anchoredPosition.But(y: y);

                yield return Routine.NextFrame();
            }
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

        public class Pool : MonoMemoryPool<Vector2, float, DamageView> {
            protected override void Reinitialize(Vector2 position, float startFilling, DamageView view) {
                view.RectTransform.anchoredPosition = position;
                view.CanvasGroup.alpha = 1f;
                view._healthBarView.FillingPercentage = startFilling;

                view.nextFreeId = 0;

                foreach (var item in view._valueViews) {
                    item.gameObject.SetActive(false);
                }
            }
        }
    }
}
