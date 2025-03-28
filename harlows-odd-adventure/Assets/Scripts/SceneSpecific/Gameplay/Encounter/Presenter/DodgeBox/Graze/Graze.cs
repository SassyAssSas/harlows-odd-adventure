using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class Graze : MonoBehaviour {
        [SerializeField, Min(1)]
        private int ThirtyFpsFramesDelay;
        private float Delay => ThirtyFpsFramesDelay / 30f;

        [SerializeField]
        private SoundConfig TensionPointsGainedSound;

        private SpriteRenderer _spriteRendererBuffer;
        private SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _spriteRendererBuffer);

        private float _lastFlickerTime;

        private CancellationTokenSource cts;
        private bool _wasPreviousColorWhite;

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

        private void OnTriggerStay2D(Collider2D collision) {
            var delayPassed = Time.time - _lastFlickerTime >= Delay;

            if (delayPassed && collision.gameObject.layer == Layers.Bullet) {
                Flicker();

                _lastFlickerTime = Time.time;

                _encounterModel.TensionPoints = Mathf.Clamp(_encounterModel.TensionPoints + 1, 0, 100);
                _encounterView.TensionPointsBar.SetValue(_encounterModel.TensionPoints, false);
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

            var twoDelaysPassed = Time.time - _lastFlickerTime >= Delay * 2;

            if (twoDelaysPassed) {
                SpriteRenderer.color = Color.red;
            }
            else {
                SpriteRenderer.color = _wasPreviousColorWhite
                    ? Color.red
                    : Color.white;

                _wasPreviousColorWhite = !_wasPreviousColorWhite;
            }

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = Mathf.Clamp01(elapsedTime + Time.deltaTime / Delay);

                SpriteRenderer.color = SpriteRenderer.color.But(a: 1f - elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
