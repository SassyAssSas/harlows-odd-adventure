using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class WarningArea : PixelPerfectMonobehaviour {
        [SerializeField]
        private SpriteRenderer _borderSpriteRenderer;

        [SerializeField]
        private SpriteRenderer _exclamationMarkSpriteRenderer;

        [SerializeField, Min(0.001f)]
        private float _warningSoundDelaySeconds = 0.1f;

        [SerializeField, Min(0.001f)]
        private float _flickerDelaySeconds = 2f / 30f;

        [SerializeField]
        private Color[] _colors;

        [SerializeField]
        private SoundConfig _warningSound;

        public Vector2 Size { get => _borderSpriteRenderer.size; set => _borderSpriteRenderer.size = value.RoundToNearestMultiple(0.025f); }
        public bool IsFlickering { get; private set; }

        private AudioPlayer _audioPlayer;

        private CancellationTokenSource cts;

        private void OnValidate() {
            _colors ??= new Color[2];

            if (_colors.Length != 2) {
                Array.Resize(ref _colors, 2);
            }
        }

        public void Initialize(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public void SetPositionAndSize(Vector2 position, Vector2 size) {
            RawPosition = position;
            Size = size;
        }

        public IEnumerator<Routine> FlickerForSecondsAndDestroyRoutine(float timeSeconds, CancellationToken cancellationToken) {
            StartFlicker(cancellationToken);

            yield return Routine.WaitForSeconds(timeSeconds, cancellationToken);

            StopFlicker();

            Destroy(gameObject);
        }

        private void StartFlicker(CancellationToken cancellationToken = default) {
            if (IsFlickering) {
                return;
            }

            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(FlickerRoutine(cts.Token));
            Routine.Run(PlayWarningSoundsRoutine(cts.Token));

            IsFlickering = true;
        }

        private void StopFlicker() {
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
                _borderSpriteRenderer.color = _colors[i];
                _exclamationMarkSpriteRenderer.color = _colors[i];

                i = i + 1 < _colors.Length
                    ? i + 1
                    : 0;

                yield return Routine.WaitForSeconds(_flickerDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> PlayWarningSoundsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _audioPlayer.PlayOneShot(_warningSound.Name);

                yield return Routine.WaitForSeconds(_warningSoundDelaySeconds);
            }
        }
    }
}
