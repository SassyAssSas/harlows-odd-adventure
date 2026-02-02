using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class CrossBomb : PixelPerfectMonobehaviour {
        [Header("Flicker")]
        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [SerializeField, Min(0.001f)]
        private float _flickerAnimationDelaySeconds;

        [SerializeField]
        private Sprite[] _flickerFrames;

        [Header("Explosion")]
        [SerializeField]
        private GameObject _explosion;

        [SerializeField]
        private SpriteRenderer _explosionMiddleSpriteRenderer;

        [SerializeField]
        private SpriteRenderer[] _horizontalLines;

        [SerializeField]
        private SpriteRenderer[] _verticalLines;

        [SerializeField, Min(0.001f)]
        private float _explosionAnimationDelaySeconds;

        [SerializeField, Min(0)]
        private int _framesAmount;

        [SerializeField]
        private Sprite[] _middleFrames;

        [SerializeField]
        private Sprite[] _horizontalFrames;

        [SerializeField]
        private Sprite[] _verticalFrames;

        [SerializeField]
        private SoundConfig _explosionSound;

        private CancellationTokenSource cts;

        private AudioPlayer _audioPlayer;

        private void OnValidate() {
            ValidateArray(ref _middleFrames, _framesAmount);
            ValidateArray(ref _horizontalFrames, _framesAmount);
            ValidateArray(ref _verticalFrames, _framesAmount);

            ValidateArray(ref _horizontalLines, 2);
            ValidateArray(ref _verticalLines, 2);

            ValidateArray(ref _flickerFrames, 2);
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public void Initialize(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            CancelAndResetCancellationTokenSource(cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < _flickerFrames.Length; i++) {
                    if (cancellationToken.IsCancellationRequested) {
                        break;
                    }

                    _spriteRenderer.sprite = _flickerFrames[i];

                    yield return Routine.WaitForSeconds(_flickerAnimationDelaySeconds);
                }
            }
        }

        public IEnumerator<Routine> ExplodeRoutine(CancellationToken cancellationToken) {
            CancelAndResetCancellationTokenSource(cancellationToken);

            _spriteRenderer.color = _spriteRenderer.color.But(a: 0);

            _audioPlayer.Play(_explosionSound.Name);

            for (int i = 0; i < _framesAmount; i++) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                foreach (var spriteRenderer in _verticalLines) {
                    spriteRenderer.sprite = _verticalFrames[i];
                }

                foreach (var spriteRenderer in _horizontalLines) {
                    spriteRenderer.sprite = _horizontalFrames[i];
                }

                _explosionMiddleSpriteRenderer.sprite = _middleFrames[i];

                yield return Routine.WaitForSeconds(_explosionAnimationDelaySeconds, cancellationToken);
            }
        }

        private void CancelAndResetCancellationTokenSource(CancellationToken cancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }

        private void ValidateArray<T>(ref T[] array, int intendedSize) {
            if (array == null) {
                array = new T[intendedSize];
            }
            else if (array.Length != intendedSize) {
                System.Array.Resize(ref array, intendedSize);
            }
        }
    }
}
