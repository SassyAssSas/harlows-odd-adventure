using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    [RequireComponent(typeof(Image))]
    public class ImageAnimation : PixelPerfectMonobehaviour {
        [SerializeField]
        private Image _image;

        [SerializeField]
        private List<Sprite> _frames;

        [SerializeField, Min(0)]
        private float _delaySeconds;

        [SerializeField]
        private bool _playOnAwake;

        [SerializeField]
        private bool _loop;

        private CancellationTokenSource cts;

        private void OnValidate() {
            _frames ??= new();
        }

        protected override void Awake() {
            base.Awake();

            if (_image == null) {
                _image = GetComponent<Image>();
                Debug.LogWarning("Assign SpriteRenderer in the inspector.");
            }

            _image.enabled = false;
        }

        private void Start() {
            if (_playOnAwake) {
                Play();
            }
        }

        public void Play(CancellationToken cancellationToken = default) {
            ResetCancellationTokenSource();

            Routine.Run(PlayInternalRoutine(cancellationToken));
        }

        public IEnumerator<Routine> PlayRoutine(CancellationToken cancellationToken = default) {
            ResetCancellationTokenSource();

            yield return Routine.WaitForSubroutine(PlayInternalRoutine(cancellationToken));
        }

        public void Stop() {
            ResetCancellationTokenSource();
        }

        private IEnumerator<Routine> PlayInternalRoutine(CancellationToken cancellationToken) {
            _image.enabled = true;

            while (_loop && !cancellationToken.IsCancellationRequested) {
                foreach (var sprite in _frames) {
                    _image.sprite = sprite;

                    yield return Routine.WaitForSeconds(_delaySeconds, cancellationToken);

                    if (cancellationToken.IsCancellationRequested) {
                        break;
                    }
                }
            }
            
            _image.enabled = false;
        }

        private void ResetCancellationTokenSource() {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();
        }
    }
}
