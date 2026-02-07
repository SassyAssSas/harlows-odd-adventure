using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class BulletBox : PixelPerfectMonobehaviour {
        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private Sprite[] _frames;

        [SerializeField, Min(0.001f)]
        private float _delaySeconds;

        [SerializeField]
        private SpriteRenderer _explosionCircle;

        [SerializeField, Min(0.001f)]
        private float _explosionTimeSeconds;

        [SerializeField]
        private float _explosionTargetDiameter;

        [SerializeField]
        private SoundConfig _explosionSound;

        private AudioPlayer _audioPlayer;

        private const int FramesAmount = 2;

        private CancellationTokenSource cts;

        private void OnValidate() {
            _frames ??= new Sprite[2];

            if (_frames.Length != 2) {
                Array.Resize(ref _frames, 2);
            }
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public void Initialize(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(FlickerInternalRoutine(cts.Token));
        }

        public IEnumerator<Routine> ExplodeAndDestroySelfRoutine(CancellationToken cancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            _audioPlayer.PlayOneShot(_explosionSound.Name);

            _spriteRenderer.color = _spriteRenderer.color.But(a: 0f);

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _explosionTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _explosionTimeSeconds)
                    : 1f;

                _explosionCircle.color = _explosionCircle.color.But(a: 1f - elapsedTime);
                _explosionCircle.transform.localScale = Vector3.Lerp(Vector3.zero, new Vector3(_explosionTargetDiameter, _explosionTargetDiameter, 1f), elapsedTime);

                yield return Routine.NextFrame();
            }

            Destroy(gameObject);

            yield break;
        }

        private IEnumerator<Routine> FlickerInternalRoutine(CancellationToken cancellationToken) {
            var i = 0;

            while (!cancellationToken.IsCancellationRequested) {
                _spriteRenderer.sprite = _frames[i];

                i = i + 1 < FramesAmount
                    ? i + 1
                    : 0;

                yield return Routine.WaitForSeconds(_delaySeconds, cancellationToken);
            }
        }
    }
}
 