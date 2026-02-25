using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class RecordSign : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private Sprite _recordSprite;

        [SerializeField]
        private Sprite _rewindSprite;

        [SerializeField, Min(0.001f)]
        private float _flickerDelay = 0.001f;

        public bool IsFlickering { get; private set; }

        private CancellationTokenSource cts;

        private void OnDestroy() {
            Stop();
        }

        public void Flicker(CancellationToken cancellationToken = default) {
            if (IsFlickering) {
                return;
            }

            IsFlickering = true;

            ResetCancellationTokenSource(cancellationToken);

            Routine.Run(FlickerRoutine(cancellationToken));
        }

        public void Stop() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            IsFlickering = false;
        }

        public void MoveToDodgeBoxCorner(Vector2 center, Vector2 size) {
            RawPosition = center + new Vector2(size.x / 2 - 0.825f, -size.y / 2 + 0.45f);
        }

        private IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _spriteRenderer.color = _spriteRenderer.color.But(a: 1f);

                yield return Routine.WaitForSeconds(_flickerDelay, cancellationToken);

                _spriteRenderer.color = _spriteRenderer.color.But(a: 0f);

                yield return Routine.WaitForSeconds(_flickerDelay, cancellationToken);
            }
        }

        public void SetState(State state) {
            _spriteRenderer.sprite = state switch {
                State.Record => _recordSprite,
                State.Rewind => _rewindSprite,
                _ => throw new System.NotImplementedException($"Unhandled case: {state}")
            };
        }

        public void SetStateAndResetFlicker(State state, CancellationToken cancellationToken = default) {
            SetState(state);

            Stop();
            Flicker(cancellationToken);
        }

        private void ResetCancellationTokenSource(CancellationToken linkedCancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedCancellationToken);
        }
        
        public enum State {
            Record = 0,
            Rewind = 1
        }
    }
}
