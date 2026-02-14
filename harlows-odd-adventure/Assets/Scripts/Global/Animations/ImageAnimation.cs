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

        private void OnDestroy() {
            Stop();
        }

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
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(PlayInternalRoutine(cts.Token));
        }

        public IEnumerator<Routine> PlayRoutine(CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(PlayInternalRoutine(cts.Token));
        }

        public void Stop() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        private IEnumerator<Routine> PlayInternalRoutine(CancellationToken cancellationToken) {
            _image.enabled = true;

            while (_loop && !cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < _frames.Count && !cancellationToken.IsCancellationRequested; i++) {
                    _image.sprite = _frames[i];

                    yield return Routine.WaitForSeconds(_delaySeconds, cancellationToken);
                }
            }

            if (_image != null) {
                _image.enabled = false;
            }
        }
    }
}
