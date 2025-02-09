using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename.Encounters {
    [RequireComponent(typeof(CanvasGroup))]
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

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private CancellationTokenSource cts;

        private int nextFreeId;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public void Show() {
            CanvasGroup.alpha = 1f;
        }

        public void Hide() {
            CanvasGroup.alpha = 0f;
        }

        public void ResetValues() {
            nextFreeId = 0;

            foreach (var view in _valueViews) {
                view.gameObject.SetActive(false);
            }
        }

        public void ResetBar() {
            _healthBarView.FillingPercentage = 1f;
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

                var t = Easing.OutExpo(elapsedTime);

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

            while (elapsedTime != 0.5f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _valueJumpAnimationTimeSeconds > 0
                    ? Mathf.Clamp(elapsedTime + Time.deltaTime / (_valueJumpAnimationTimeSeconds / 2), 0, 0.5f)
                    : 1f;

                var t = Easing.OutSine(elapsedTime * 2);
                var y = Mathf.Lerp(startY, targetY, t);

                _valueViews[viewId].rectTransform.anchoredPosition = _valueViews[viewId].rectTransform.anchoredPosition.But(y: y);

                yield return Routine.NextFrame();
            }

            elapsedTime = 0f;

            while (elapsedTime != 0.5f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _valueFallAnimationTimeSeconds > 0
                   ? Mathf.Clamp(elapsedTime + Time.deltaTime / (_valueFallAnimationTimeSeconds / 2), 0, 0.5f)
                   : 1f;

                var t = Easing.OutBounce(elapsedTime * 2);
                var y = Mathf.Lerp(targetY, startY, t);

                _valueViews[viewId].rectTransform.anchoredPosition = _valueViews[viewId].rectTransform.anchoredPosition.But(y: y);

                yield return Routine.NextFrame();
            }
        }

        public class Pool : MonoMemoryPool<DamageView> {
            protected override void Reinitialize(DamageView item) {
                item.ResetBar();
                item.ResetValues();
            }
        }
    }
}
