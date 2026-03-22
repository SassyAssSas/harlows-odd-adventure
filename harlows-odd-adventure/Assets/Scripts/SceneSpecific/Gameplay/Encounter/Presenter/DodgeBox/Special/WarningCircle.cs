using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class WarningCircle : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;
        public float Alpha {
            get => _spriteRenderer.color.a;
            set => _spriteRenderer.color = _spriteRenderer.color.But(a: value);
        }

        [SerializeField]
        private float _targetAlpha;

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public IEnumerator<Routine> ShowRoutine(Vector2 position, float startRadius, float timeSeconds, CancellationToken cancellationToken = default) {
            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(ShowInternalRoutine(position, startRadius, timeSeconds, cts.Token));
        }

        public IEnumerator<Routine> ShowAndDestroyRoutine(Vector2 position, float startRadius, float timeSeconds, CancellationToken cancellationToken = default, bool destroyOnCancellation = true) {
            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(ShowInternalRoutine(position, startRadius, timeSeconds, cts.Token));

            if (destroyOnCancellation) {
                Destroy(gameObject);
            }
        }

        private IEnumerator<Routine> ShowInternalRoutine(Vector2 position, float startRadius, float timeSeconds, CancellationToken cancellationToken) {
            var startDiameter = startRadius * 2;

            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                Alpha = Mathf.Lerp(0f, _targetAlpha, Easing.OutSine(t));

                SetLocalScale(Mathf.Lerp(startDiameter, 0f, t));
            });
        }

        private void ResetCancellationTokenSource(CancellationToken linkedCancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedCancellationToken);
        }
    }
}
