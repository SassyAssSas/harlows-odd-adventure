using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class WarningRay : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;
        public float Alpha {
            get => _spriteRenderer.color.a;
            set => _spriteRenderer.color = _spriteRenderer.color.But(a: value);
        }
        
        [SerializeField]
        private float _targetAlpha;

        private CancellationTokenSource cts;

        public void Show(Vector2 position, float width, float angle, float timeSeconds, CancellationToken cancellationToken, float length = 50f) {
            ResetCancellationTokenSource(cancellationToken);

            Routine.Run(ShowInternalRoutine(position, width, length, angle, timeSeconds, cts.Token));
        }

        public void ShowAndDestroy(Vector2 position, float width, float angle, float timeSeconds, CancellationToken cancellationToken, float length = 50f) {
            ResetCancellationTokenSource(cancellationToken);

            Routine.Run(ShowAndDestroyInternalRoutine(position, width, length, angle, timeSeconds, cts.Token));
        }

        public IEnumerator<Routine> ShowRoutine(Vector2 position, float width, float angle, float timeSeconds, CancellationToken cancellationToken, float length = 50f) {
            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(ShowInternalRoutine(position, width, length, angle, timeSeconds, cts.Token));
        }

        public IEnumerator<Routine> ShowAndDestroyRoutine(Vector2 position, float width, float angle, float timeSeconds, CancellationToken cancellationToken, float length = 50f) {
            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(ShowAndDestroyInternalRoutine(position, width, length, angle, timeSeconds, cts.Token));
        }

        private IEnumerator<Routine> ShowInternalRoutine(Vector2 position, float width, float length, float angle, float timeSeconds, CancellationToken cancellationToken) {
            SetRawPositionAndRotation(position, angle);
            transform.localScale = new Vector3(width, length, 1f);
            
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                Alpha = Mathf.Lerp(0f, _targetAlpha, Easing.OutSine(t));
                transform.localScale = transform.localScale.But(x: Mathf.Lerp(width, 0f, t));
            });
        }

        private IEnumerator<Routine> ShowAndDestroyInternalRoutine(Vector2 position, float width, float length, float angle, float timeSeconds, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(ShowInternalRoutine(position, width, length, angle, timeSeconds, cancellationToken));
            
            Destroy(gameObject);
        }

        private void ResetCancellationTokenSource(CancellationToken cancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }
    }
}
