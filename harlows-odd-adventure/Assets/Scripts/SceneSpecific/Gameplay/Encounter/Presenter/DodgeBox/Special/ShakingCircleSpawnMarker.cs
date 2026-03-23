using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer))]
    public class ShakingCircleSpawnMarker : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;

        private CancellationTokenSource cts;
        
        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public IEnumerator<Routine> PerformAndDestroyRoutine(Config config, CancellationToken cancellationToken) {
            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(PerformAndDestroyInternalRoutine(config, cancellationToken));
        }

        private IEnumerator<Routine> PerformAndDestroyInternalRoutine(Config config, CancellationToken cancellationToken) {
            var maxSize = config.MiddleSize + config.SizeOffset;
            var minSize = config.MiddleSize - config.SizeOffset;

            yield return Routine.DoOverTime(config.ExpandTimeSeconds, cancellationToken, (t) => {
                _spriteRenderer.color = _spriteRenderer.color.But(a: Easing.InSine(t));
                SetLocalScale(Mathf.Lerp(0f, maxSize, Easing.OutSine(t)));
            });

            for (int i = 0; i < config.WobbleCyclesAmount; i++) {
                yield return Routine.DoOverTime(config.WobbleTimeSeconds, cancellationToken, (t) => {
                    SetLocalScale(Mathf.Lerp(maxSize, minSize, t));
                });

                yield return Routine.DoOverTime(config.WobbleTimeSeconds, cancellationToken, (t) => {
                    SetLocalScale(Mathf.Lerp(minSize, maxSize, t));
                });
            }

            var maxAnimationSize = maxSize + 1.5f;

            yield return Routine.DoOverTime(config.DisappearTimeSeconds, cancellationToken, (t) => {
                _spriteRenderer.color = _spriteRenderer.color.But(a: Easing.OutSine(1f - t));
                SetLocalScale(Mathf.Lerp(maxSize, maxAnimationSize, t));
            });
        }

        private void ResetCancellationTokenSource(CancellationToken linkedCancellationTokenSource) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedCancellationTokenSource);
        }

        [System.Serializable]
        public struct Config {
            [field: SerializeField]
            public float MiddleSize { get; private set; }

            [field: SerializeField]
            public float SizeOffset { get; private set; }

            [field: SerializeField]
            public float ExpandTimeSeconds { get; private set; }

            [field: SerializeField]
            public float WobbleTimeSeconds { get; private set; }

            [field: SerializeField]
            public float DisappearTimeSeconds { get; private set; }

            [field: SerializeField]
            public int WobbleCyclesAmount { get; private set; }

            public Config(float middleSize, float sizeOffset, float expandTimeSeconds, float wobbleTimeSeconds, float disappearTimeSeconds, int wobbleCyclesAmount) {
                MiddleSize = middleSize;
                SizeOffset = sizeOffset;
                ExpandTimeSeconds = expandTimeSeconds;
                WobbleTimeSeconds = wobbleTimeSeconds;
                DisappearTimeSeconds = disappearTimeSeconds;
                WobbleCyclesAmount = wobbleCyclesAmount;
            }
        }
    }
}
