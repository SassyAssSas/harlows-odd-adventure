using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class DamageView : MonoBehaviour {
        [SerializeField]
        private BarDisplay _healthBarView;

        [SerializeField]
        private TextMeshProUGUI _valueView;

        [SerializeField]
        private float _displayTimeAfterAnimation = 2f;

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

        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public IEnumerator<Routine> DisplayDamageRoutine(int damage, float startFilling, float targetFilling, CancellationToken cancellationToken) {
            gameObject.SetActive(true);

            var awaiters = new RoutineAwaiter[] {
                Routine.Run(AnimateBarSlideRoutine(startFilling, targetFilling, cancellationToken)),
                Routine.Run(AnimateValueJumpRoutine(damage, cancellationToken))
            };

            yield return Routine.WaitForAll(awaiters);

            yield return Routine.WaitForSeconds(_displayTimeAfterAnimation);

            gameObject.SetActive(false);
        }

        private IEnumerator<Routine> AnimateBarSlideRoutine(float startFilling, float targetFilling, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = Mathf.Clamp01(elapsedTime + Time.deltaTime / _barSlideAnimationTimeSeconds);

                var t = Easing.OutExpo(elapsedTime);

                _healthBarView.FillingPercentage = Mathf.Lerp(startFilling, targetFilling, t);

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateValueJumpRoutine(int damage, CancellationToken cancellationToken) {
            _valueView.text = damage.ToString();

            var elapsedTime = 0f;

            var startY = 21;
            var targetY = startY + _valueJumpAnimationHeight;

            while (elapsedTime != 0.5f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = Mathf.Clamp(elapsedTime + Time.deltaTime / (_valueJumpAnimationTimeSeconds / 2), 0, 0.5f);

                var t = Easing.OutSine(elapsedTime * 2);
                var y = Mathf.Lerp(startY, targetY, t);

                _valueView.rectTransform.anchoredPosition = _valueView.rectTransform.anchoredPosition.But(y: y);

                yield return Routine.NextFrame();
            }

            elapsedTime = 0f;

            while (elapsedTime != 0.5f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = Mathf.Clamp(elapsedTime + Time.deltaTime / (_valueFallAnimationTimeSeconds / 2), 0, 0.5f);

                var t = Easing.OutBounce(elapsedTime * 2);
                var y = Mathf.Lerp(targetY, startY, t);

                _valueView.rectTransform.anchoredPosition = _valueView.rectTransform.anchoredPosition.But(y: y);

                yield return Routine.NextFrame();
            }
        }

        public class Pool : MonoMemoryPool<DamageView> {
            
        }
    }
}
