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

        [SerializeField, GetComponent]
        private Collider2D _collider;

        [field: SerializeField]
        public float TensionPoints { get; set; } = 1f;

        private BulletType _bulletType;
        public BulletType Type {
            get => _bulletType;
            set {
                _bulletType = value;
                _spriteRenderer.color = value switch {
                    BulletType.Default => Color.white,
                    BulletType.Blue => new Color32(19, 169, 253, 255),
                    BulletType.Orange => new Color32(255, 160, 60, 255),
                    _ => throw new System.NotImplementedException($"Unhandled case: {value}"),
                };
            }
        }

        public int SortingOrder {
            get => _spriteRenderer.sortingOrder;
            set => _spriteRenderer.sortingOrder = value;
        }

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

        public bool ColliderEnabled {
            get => _collider.enabled;
            set => _collider.enabled = value;
        }

        public bool IsFadingOut { get; private set; }

        private bool takenTensionPoints;

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;           
        }

        public void ResetTensionPoints() {
            takenTensionPoints = false;
        }

        public bool TryTakeTensionPoints(out float tensionPoints) {
            if (takenTensionPoints) {
                tensionPoints = 0;
                return false;
            }

            takenTensionPoints = true;
            tensionPoints = TensionPoints;

            return true;
        }

        public void FadeIn(float timeSeconds, CancellationToken cancellationToken = default, float delay = 0f) {
            ResetCancellationTokenSource(cancellationToken);

            IsFadingOut = false;

            Routine.Run(FadeInInternalRoutine(timeSeconds, cts.Token, delay));
        }

        public IEnumerator<Routine> FadeInRoutine(float timeSeconds, CancellationToken cancellationToken = default, float delay = 0f) {
            ResetCancellationTokenSource(cancellationToken);

            IsFadingOut = false;

            yield return Routine.WaitForSubroutine(FadeInInternalRoutine(timeSeconds, cts.Token, delay));
        }

        private IEnumerator<Routine> FadeInInternalRoutine(float timeSeconds, CancellationToken cancellationToken, float delay) {
            if (delay > 0f) {
                yield return Routine.WaitForSeconds(delay, cancellationToken);
            }

            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                Alpha = Easing.InSine(t);
            });
        }

        public void FadeOut(float timeSeconds, CancellationToken cancellationToken = default, float delay = 0f) {
            ResetCancellationTokenSource(cancellationToken);

            IsFadingOut = true;

            Routine.Run(FadeOutInternalRoutine(timeSeconds, cts.Token, delay));
        }

        public IEnumerator<Routine> FadeOutRoutine(float timeSeconds, CancellationToken cancellationToken = default, float delay = 0f) {
            ResetCancellationTokenSource(cancellationToken);

            IsFadingOut = true;

            yield return Routine.WaitForSubroutine(FadeOutInternalRoutine(timeSeconds, cts.Token, delay));
        }

        public IEnumerator<Routine> FadeOutAndDestroyRoutine(float timeSeconds, CancellationToken cancellationToken = default, bool destroyOnCancellation = true, float delay = 0f) {
            ResetCancellationTokenSource(cancellationToken);

            IsFadingOut = true;

            yield return Routine.WaitForSubroutine(FadeOutInternalRoutine(timeSeconds, cts.Token, delay));

            if (destroyOnCancellation) {
                Destroy(gameObject);
            }
        }

        private IEnumerator<Routine> FadeOutInternalRoutine(float timeSeconds, CancellationToken cancellationToken, float delay) {
            if (delay > 0f) {
                yield return Routine.WaitForSeconds(delay, cancellationToken);
            }

            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                Alpha = Easing.OutSine(1f - t);
            });
        }

        private void ResetCancellationTokenSource(CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }
    }
}
