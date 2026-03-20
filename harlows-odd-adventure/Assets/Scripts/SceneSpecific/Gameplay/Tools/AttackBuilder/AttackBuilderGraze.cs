using System.Threading;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer))]
    public class AttackBuilderGraze : Graze {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;

        [SerializeField, GetComponent]
        private Collider2D _collider;

        [SerializeField, Min(1)]
        private int ThirtyFpsFramesDelay;
        private float Delay => ThirtyFpsFramesDelay / 30f;

        [SerializeField, Min(0f)]
        private float _whiteColorTimeSeconds = 0.134f;

        [SerializeField, Min(0f)]
        private float _nextColorDelaySeconds = 0.033f;

        [SerializeField]
        private SoundConfig TensionPointsGainedSound;

        public override bool IsEnabled { get; set; } = true;

        private bool wasPreviousColorWhite;
        private float lastFlickerTime;

        private static readonly Color[] Colors = new Color[] {
            Color.white,
            new Color32(255, 154, 213, 255),
            new Color32(255, 64, 64, 255),
            new Color32(128, 0, 0, 255),
            new Color32(128, 0, 0, 0)
        };

        private CancellationTokenSource cts;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public override void TryGraze() {
            var delayPassed = Time.time - lastFlickerTime >= Delay;

            if (!IsEnabled || !delayPassed) {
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
                    }
                }
                else {
                    Debug.LogError($"GameObject on Bullet layer is missing the {nameof(Bullet)} component.", collider.gameObject);
                }
            }
        }

        public void Flicker() {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();

            Routine.Run(FlickerRoutine(cts.Token));
        }

        private IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            _audioPlayer.PlayOneShot(TensionPointsGainedSound.Name);

            _spriteRenderer.color = Colors[0];

            yield return Routine.WaitForSeconds(_whiteColorTimeSeconds, cancellationToken);

            for (int i = 1; i < Colors.Length && !cancellationToken.IsCancellationRequested; i++) {
                _spriteRenderer.color = Colors[i];

                yield return Routine.WaitForSeconds(_nextColorDelaySeconds, cancellationToken);
            }
        }
    }
}
