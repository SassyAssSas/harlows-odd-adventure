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
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;
        public RectTransform RectTransform => _rectTransform;

        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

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

        private CancellationTokenSource healthBarCancellationTokenSource;

        private int nextFreeId;

        private void OnDestroy() {
            healthBarCancellationTokenSource?.Cancel();
            healthBarCancellationTokenSource?.Dispose();
            healthBarCancellationTokenSource = null;
        }

        public void StackMissValue(Color color, float targetFilling) {
            Routine.Run(AnimateValueJumpRoutine("miss", color, nextFreeId));

            nextFreeId++;
        }

        public void StackBlockedValue(Color color, float targetFilling) {
            Routine.Run(AnimateValueJumpRoutine("blocked", color, nextFreeId));

            nextFreeId++;
        }

        public void StackDamageValue(int damage, Color color, float targetFilling, CancellationToken cancellationToken = default) {
            ResetHealthBarCancellationTokenSource(cancellationToken);

            Routine.Run(AnimateBarSlideRoutine(targetFilling, healthBarCancellationTokenSource.Token));
            Routine.Run(AnimateValueJumpRoutine(damage.ToString(), color, nextFreeId));

            nextFreeId++;
        }

        public void ShowDamageWithoutValue(float targetFilling, CancellationToken cancellationToken = default) {
            ResetHealthBarCancellationTokenSource(cancellationToken);

            Routine.Run(AnimateBarSlideRoutine(targetFilling, healthBarCancellationTokenSource.Token));
        }

        public IEnumerator<Routine> ShowDamageWithoutValueRoutine(float targetFilling, CancellationToken cancellationToken = default) {
            ResetHealthBarCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(AnimateBarSlideRoutine(targetFilling, healthBarCancellationTokenSource.Token));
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

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken = default) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _disappearTimeSeconds != 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _disappearTimeSeconds)
                    : 1f;

                _canvasGroup.alpha = 1f - elapsedTime;

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateValueJumpRoutine(string value, Color color, int viewId, CancellationToken cancellationToken = default) {
            if (viewId >= _valueViews.Length) {
                Debug.LogWarning("Ran out of value views.");
                yield break;
            }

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

        private void ResetHealthBarCancellationTokenSource(CancellationToken linkedCancellationToken) {
            healthBarCancellationTokenSource?.Cancel();
            healthBarCancellationTokenSource?.Dispose();

            healthBarCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(linkedCancellationToken);
        }
        
        public class Pool : MonoMemoryPool<Vector2, float, DamageView> {
            protected override void Reinitialize(Vector2 position, float startFilling, DamageView view) {
                view.RectTransform.anchoredPosition = position;
                view._canvasGroup.alpha = 1f;
                view._healthBarView.FillingPercentage = startFilling;

                view.nextFreeId = 0;

                foreach (var item in view._valueViews) {
                    item.gameObject.SetActive(false);
                }
            }
        }
    }
}
