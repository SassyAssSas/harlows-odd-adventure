using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class Bullet : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;
        protected SpriteRenderer SpriteRenderer => _spriteRenderer;
        
        public float Alpha {
            get => _spriteRenderer.color.a;
            set => _spriteRenderer.color = _spriteRenderer.color.But(a: value);
        }

        public bool FlipX {
            get => _spriteRenderer.flipX;
            set => _spriteRenderer.flipX = value;
        }

        public bool FlipY {
            get => _spriteRenderer.flipY;
            set => _spriteRenderer.flipY = value;
        }

        public bool IsFadingOut { get; private set; }

        private CancellationTokenSource cts;
        
        public IEnumerator<Routine> FadeInRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            IsFadingOut = false;

            yield return Routine.WaitForSubroutine(FadeInInternalRoutine(timeSeconds, cancellationToken));

            cts?.Dispose();
            cts = null;
        }

        public IEnumerator<Routine> FadeOutRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            IsFadingOut = true;

            yield return Routine.WaitForSubroutine(FadeOutInternalRoutine(timeSeconds, cancellationToken));

            cts?.Dispose();
            cts = null;
        }

        public IEnumerator<Routine> FadeOutAndDestroyRoutine(float timeSeconds, CancellationToken cancellationToken = default, bool destroyOnCancellation = true) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            IsFadingOut = true;

            yield return Routine.WaitForSubroutine(FadeOutInternalRoutine(timeSeconds, cancellationToken));

            if (destroyOnCancellation) {
                Destroy(gameObject);
            }

            cts?.Dispose();
            cts = null;
        }

        private IEnumerator<Routine> FadeInInternalRoutine(float timeSeconds, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                Alpha = Easing.InSine(elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> FadeOutInternalRoutine(float timeSeconds, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                Alpha = Easing.OutSine(1f - elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
