using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class DefaultGraze : Graze {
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

        private float lastFlickerTime;

        private CancellationTokenSource cts;

        private static readonly Color[] Colors = new Color[] {
            Color.white,
            new Color32(255, 154, 213, 255),
            new Color32(255, 64, 64, 255),
            new Color32(128, 0, 0, 255),
            new Color(0, 0, 0, 0)
        };

        private AudioPlayer _audioPlayer;
        private EncounterModel _encounterModel;
        private EncounterView _encounterView;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, EncounterModel model, EncounterView view) {
            _audioPlayer = audioPlayer;
            _encounterModel = model;
            _encounterView = view;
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

                        _encounterModel.TensionPoints = Mathf.Clamp(_encounterModel.TensionPoints + 1, 0, 100);
                        _encounterView.TensionPointsBar.SetValue(_encounterModel.TensionPoints, false);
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
