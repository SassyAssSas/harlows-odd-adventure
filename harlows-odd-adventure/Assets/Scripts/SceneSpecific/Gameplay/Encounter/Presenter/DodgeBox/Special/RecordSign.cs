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
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public void Flicker(CancellationToken cancellationToken = default) {
            if (IsFlickering) {
                return;
            }

            IsFlickering = true;

            ResetCancellationTokenSource(cancellationToken);

            Routine.Run(FlickerRoutine(cts.Token));
        }

        public void Stop() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            IsFlickering = false;
        }

        public void MoveToDodgeBoxCorner(DodgeBox dodgeBox) {
            RawPosition = dodgeBox.RawPosition + new Vector2(dodgeBox.Size.x / 2 - 0.825f, -dodgeBox.Size.y / 2 + 0.45f);
        }

        public void MoveToDodgeBoxCorner(Vector2 center, Vector2 size) {
            RawPosition = center + new Vector2(size.x / 2 - 0.825f, -size.y / 2 + 0.45f);
        }

        public void Record() {
            SetState(State.Record);
        }

        public void RecordAndResetFlicker(CancellationToken cancellationToken = default) {
            SetStateAndResetFlicker(State.Record, cancellationToken);
        }

        public void Rewind() {
            SetState(State.Rewind);
        }

        public void RewindAndResetFlicker(CancellationToken cancellationToken = default) {
            SetStateAndResetFlicker(State.Rewind, cancellationToken);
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

        private IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _spriteRenderer.color = _spriteRenderer.color.But(a: 1f);

                yield return Routine.WaitForSeconds(_flickerDelay, cancellationToken);

                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                _spriteRenderer.color = _spriteRenderer.color.But(a: 0f);

                yield return Routine.WaitForSeconds(_flickerDelay, cancellationToken);
            }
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
