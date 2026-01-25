using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAnimation : PixelPerfectMonobehaviour {
        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private List<Sprite> _frames;

        [SerializeField, Min(0)]
        private float _delaySeconds;

        private CancellationTokenSource cts;

        private void OnValidate() {
            _frames ??= new();
        }

        protected override void Awake() {
            base.Awake();

            if (_spriteRenderer == null) {
                _spriteRenderer = GetComponent<SpriteRenderer>();
                Debug.LogWarning("Assign SpriteRenderer in the inspector.");
            }

            _spriteRenderer.enabled = false;
        }
        
        public void Play(CancellationToken cancellationToken = default) {
            ResetCts();

            Routine.Run(PlayInternalRoutine(cancellationToken));
        }

        public IEnumerator<Routine> PlayRoutine(CancellationToken cancellationToken = default) {
            ResetCts();

            yield return Routine.WaitForSubroutine(PlayInternalRoutine(cancellationToken));
        }

        public void Stop() {
            ResetCts();
        }

        private IEnumerator<Routine> PlayInternalRoutine(CancellationToken cancellationToken) {
            _spriteRenderer.enabled = true;

            foreach (var sprite in _frames) {
                _spriteRenderer.sprite = sprite;

                yield return Routine.WaitForSeconds(_delaySeconds, cancellationToken);

                if (cancellationToken.IsCancellationRequested) {
                    break;
                }
            }

            _spriteRenderer.enabled = false;
        } 

        private void ResetCts() {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();
        }
    }
}
