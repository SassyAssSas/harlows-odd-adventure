using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class CrossBomb : Bullet {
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

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _warningSound;

        [SerializeField]
        private SoundConfig _explosionSound;

        public float CycleTimeSeconds => _flickerAnimationDelaySeconds * 2;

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
            cts = null;
        }

        public void Initialize(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> FlickerAndExplodeRoutine(int flickerCycles = 2, CancellationToken cancellationToken = default, bool playWarningSound = false, float delaySeconds = 0f) {
            CancelAndResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSeconds(delaySeconds, cancellationToken);

            yield return Routine.WaitForSubroutine(FlickerRoutine(flickerCycles, playWarningSound, cancellationToken));

            yield return Routine.WaitForSubroutine(ExplodeRoutine(cancellationToken));

            Destroy(gameObject);
        }

        private IEnumerator<Routine> FlickerRoutine(int flickerCycles, bool playWarningSound, CancellationToken cancellationToken) {
            for (int i = 0; i < flickerCycles && !cancellationToken.IsCancellationRequested; i++) {
                if (playWarningSound) {
                    _audioPlayer.PlayOneShot(_warningSound.Name);
                }
                
                for (int j = 0; j < _flickerFrames.Length && !cancellationToken.IsCancellationRequested; j++) {
                    SpriteRenderer.sprite = _flickerFrames[j];
                    
                    yield return Routine.WaitForSeconds(_flickerAnimationDelaySeconds, cancellationToken);
                }
            }
        }

        private IEnumerator<Routine> ExplodeRoutine(CancellationToken cancellationToken) {
            if (cancellationToken.IsCancellationRequested) {
                yield break;
            }

            _explosion.SetActive(true);

            SpriteRenderer.color = SpriteRenderer.color.But(a: 0);

            _audioPlayer.PlayOneShot(_explosionSound.Name);

            for (int i = 0; i < _framesAmount && !cancellationToken.IsCancellationRequested; i++) {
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
