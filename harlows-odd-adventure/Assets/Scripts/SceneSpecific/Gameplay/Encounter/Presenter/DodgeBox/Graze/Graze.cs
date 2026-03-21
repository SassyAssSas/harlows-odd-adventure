using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class Graze : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;

        [SerializeField, GetComponentInChildren]
        private Collider2D _collider;

        [Header("Timings")]
        [SerializeField, Min(0f)]
        private double _grazeMinDelaySeconds;

        [SerializeField, Min(0f)]
        private float _whiteColorTimeSeconds = 0.134f;

        [SerializeField, Min(0f)]
        private float _nextColorDelaySeconds = 0.033f;

        [Header("Audio")]
        [SerializeField]
        private SoundConfig TensionPointsGainedSound;

        [Header("Boosts")]
        [SerializeField, Min(0f)]
        private float _extraSizePercentage;

        [SerializeField]
        private Sprite[] _sprites;
        
        public bool IsEnabled { get; set; } = true;

        private CancellationTokenSource cts;

        protected static readonly Color[] Colors = new Color[] {
            Color.white,
            new Color32(255, 154, 213, 192),
            new Color32(255, 128, 128, 128),
            new Color32(128, 0, 0, 64),
            new Color(0, 0, 0, 0)
        };

        private double lastFlickerTime;

        private AudioPlayer _audioPlayer;
        protected AudioPlayer AudioPlayer;

        protected abstract void OnGraze();
        protected abstract int GetGrazeAreaScale();

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public void Initialize() {
            var scale = GetGrazeAreaScale();

            if (scale < 1 || scale > _sprites.Length) {
                Debug.LogWarning("Graze scale value is out of range!");
                scale = Mathf.Clamp(scale, 1, _sprites.Length);
            }

            var size = 1f + (scale - 1) * _extraSizePercentage;
            _collider.gameObject.transform.localScale = new Vector3(size, size, 1f);
           
            _spriteRenderer.sprite = _sprites[scale - 1];
            lastFlickerTime = double.NegativeInfinity;
        }

        public void TryGraze() {
            if (!IsEnabled || Time.timeAsDouble - _grazeMinDelaySeconds < lastFlickerTime) {
                return;
            }

            var colliders = new List<Collider2D>();
            _collider.Overlap(new ContactFilter2D() { layerMask = Layers.BulletLayerMask, useLayerMask = true }, colliders);
            
            foreach (var collider in colliders) {
                if (collider.gameObject.TryGetComponent(out Bullet bullet)) {
                    if (bullet.TensionPoints > 0) {
                        bullet.TensionPoints--;

                        Flicker();

                        lastFlickerTime = Time.time;

                        OnGraze();
                    }
                }
                else {
                    Debug.LogError($"GameObject on Bullet layer is missing the {nameof(Bullet)} component.", collider.gameObject);
                }
            }
        }

        private void Flicker() {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();

            Routine.Run(FlickerRoutine(cts.Token));
        }

        private IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            _audioPlayer.PlayOneShot(TensionPointsGainedSound.Name);

            _spriteRenderer.color = Colors[0];

            yield return Routine.WaitForSeconds(_whiteColorTimeSeconds, cancellationToken);

            for (int i = 1; i < 3 && !cancellationToken.IsCancellationRequested; i++) {
                var startColor = _spriteRenderer.color;

                yield return Routine.DoOverTime(_nextColorDelaySeconds, cancellationToken, (t) => {
                    _spriteRenderer.color = Color.Lerp(startColor, Colors[i], t);
                });
            }

            yield return Routine.WaitWhile(() => IsEnabled && IsTouchingBullets(), cancellationToken);

            for (int i = 3; i < Colors.Length && !cancellationToken.IsCancellationRequested; i++) {
                var startColor = _spriteRenderer.color;

                yield return Routine.DoOverTime(_nextColorDelaySeconds, cancellationToken, (t) => {
                    _spriteRenderer.color = Color.Lerp(startColor, Colors[i], t);
                });
            }
        }

        private bool IsTouchingBullets() {
            var colliders = new List<Collider2D>();
            _collider.Overlap(new ContactFilter2D() { layerMask = Layers.BulletLayerMask, useLayerMask = true }, colliders);

            return colliders.Count > 0;
        }
    }
}
