using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class ConeBomb : Bullet {
        [SerializeField, Min(0.001f)]
        private float _delaySeconds = 2f / 30f;

        [SerializeField]
        private Sprite[] _frames;

        public bool IsFlickering { get; private set; }

        private CancellationTokenSource cts;

        private void OnValidate() {
            _frames ??= new Sprite[2];

            if (_frames.Length != 2) {
                Array.Resize(ref _frames, 2);
            }
        }

        public void StartFlicker(CancellationToken cancellationToken = default) {
            if (IsFlickering) {
                return;
            }

            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(FlickerRoutine(cts.Token));

            IsFlickering = true;
        }

        public void StopFlicker() {
            if (!IsFlickering) {
                return;
            }

            cts?.Cancel();
            cts?.Dispose();

            IsFlickering = false;
        }

        private IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            var i = 0;

            while (!cancellationToken.IsCancellationRequested) {
                SpriteRenderer.sprite = _frames[i];

                i = i + 1 < _frames.Length
                    ? i + 1
                    : 0;

                yield return Routine.WaitForSeconds(_delaySeconds, cancellationToken);
            }
        }
    }
}
