using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(CanvasGroup))]
    public class BitchBusterSkillView : SkillViewStrategy {
        [SerializeField]
        private CanvasGroup _knivesCanvasGroup;

        [SerializeField]
        private CanvasGroup _firstWavesCanvasGroup;

        [SerializeField]
        private CanvasGroup _secondaryWavesCanvasGroup;

        [Header("Knives Movement")]
        [SerializeField, Min(0f)]
        private float _startRadius;

        [SerializeField, Min(0f)]
        private float _chargeRadius;

        [SerializeField, Min(0f)]
        private float _targetRadius;

        [Header("Waves Movement")]
        [SerializeField, Min(0f)]
        private float _wavesStartRadius;

        [SerializeField, Min(0f)]
        private float _waveFirstLayerTargetRadius;

        [SerializeField, Min(0f)]
        private float _waveSecondLayerTargetRadius;

        [Header("Waves Deforming")]
        [SerializeField, Min(0f)]
        private Vector2 _waveStartSize;

        [SerializeField, Min(0f)]
        private Vector2 _waveTargetSize;

        [Header("Waves Color")]
        [SerializeField]
        private Color _waveStartColor;

        [SerializeField]
        private Color _waveTargetColor;

        [Header("Timings")]
        [SerializeField, Min(0f)]
        private float _chargeTimeSeconds;

        [SerializeField, Min(0f)]
        private float _moveToTargetTimeSeconds;
        
        [SerializeField, Min(0f)]
        private float _wavesMovementTimeSeconds;
    
        [SerializeField, Min(0f)]
        private float _afterimagesLayerStartMovementDelaySeconds;

        [SerializeField, Min(0f)]
        private float _knivesFadeOutTimeSeconds;


        [SerializeField]
        private BitchBusterKnife[] _knives;

        [SerializeField]
        private Image[] _frontWaves;

        [SerializeField]
        private Image[] _secondaryWaves;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _throwSound;

        [SerializeField]
        private SoundConfig _hitSound;

        private CancellationTokenSource cts;

        protected override void Awake() {
            base.Awake();

            if (_frontWaves.Length != _secondaryWaves.Length) {
                Debug.LogError("Front waves and secondary waves amount must be the same.");
            }
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public override IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(PerformInternalRoutine(cts.Token));
        }

        private IEnumerator<Routine> PerformInternalRoutine(CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_chargeTimeSeconds, cancellationToken, (t) => {
                SetKnivesRadius(Mathf.Lerp(_startRadius, _chargeRadius, Easing.OutSine(t)));
                _knivesCanvasGroup.alpha = Easing.InSine(t);
            });

            AudioPlayer.PlayOneShot(_throwSound.Name);

            Routine.Run(MoveKnivesAfterimages(_chargeRadius, _targetRadius, _moveToTargetTimeSeconds, Easing.InSine, cancellationToken));

            yield return Routine.DoOverTime(_moveToTargetTimeSeconds, cancellationToken, (t) => {
                SetKnivesLayerRadius(0, Mathf.Lerp(_chargeRadius, _targetRadius, Easing.InSine(t)));
            });

            SetKnivesLayerAlpha(0, 0f);

            AudioPlayer.PlayOneShot(_hitSound.Name);

            _firstWavesCanvasGroup.alpha = 1f;
            _secondaryWavesCanvasGroup.alpha = 1f;

            var step = 360f / _frontWaves.Length;

            yield return Routine.DoOverTime(_wavesMovementTimeSeconds, cancellationToken, (t) => {
                var alpha = Easing.OutSine(1f - t);
                _firstWavesCanvasGroup.alpha = alpha;
                _secondaryWavesCanvasGroup.alpha = alpha;

                var firstRadius = Mathf.Lerp(_wavesStartRadius, _waveFirstLayerTargetRadius, Easing.InOutSine(t));
                var secondRadius = Mathf.Lerp(_wavesStartRadius, _waveSecondLayerTargetRadius, Easing.InOutSine(t));

                for (int i = 0; i < _frontWaves.Length; i++) {
                    var rotation = Quaternion.Euler(0f, 0f, step * i + 45f);
                    var size = Vector2.Lerp(_waveStartSize, _waveTargetSize, t);
                    var color = Color.Lerp(_waveStartColor, _waveTargetColor, t);

                    _frontWaves[i].rectTransform.anchoredPosition = rotation * new Vector2(0f, firstRadius);
                    _frontWaves[i].rectTransform.sizeDelta = size;
                    _frontWaves[i].color = color;

                    _secondaryWaves[i].rectTransform.anchoredPosition = rotation * new Vector2(0f, secondRadius);
                    _secondaryWaves[i].rectTransform.sizeDelta = size;
                    _secondaryWaves[i].color = color;
                }
            });
        }

        private IEnumerator<Routine> MoveKnivesAfterimages(float startRadius, float targetRadius, float timeSeconds, Func<float, float> easing, CancellationToken cancellationToken) {
            var length = _knives[0].Images.Length;

            for (int i = 1; i < length && !cancellationToken.IsCancellationRequested; i++) {
                yield return Routine.WaitForSeconds(_afterimagesLayerStartMovementDelaySeconds, cancellationToken);

                Routine.Run(MoveAndHideKnivesLayerRoutine(i, startRadius, targetRadius, timeSeconds, easing, cancellationToken));
            }
        }

        private IEnumerator<Routine> MoveAndHideKnivesLayerRoutine(int layer, float startRadius, float targetRadius, float timeSeconds, Func<float, float> easing, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                SetKnivesLayerRadius(layer, Mathf.Lerp(startRadius, targetRadius, easing.Invoke(t)));
            });

            yield return Routine.WaitForSubroutine(FadeOutKnivesLayerRoutine(layer, _knivesFadeOutTimeSeconds, cancellationToken));
        }

        private void SetKnivesRadius(float value) {
            var length = _knives[0].Images.Length;

            for (int i = 0; i < length; i++) {
                SetKnivesLayerRadius(i, value);
            }
        }

        private void SetKnivesLayerRadius(int layer, float value) {
            var step = 360f / _knives.Length;

            for (int i = 0; i < _knives.Length; i++) {
                _knives[i].Images[layer].rectTransform.anchoredPosition = Quaternion.Euler(0f, 0f, step * i) * new Vector2(0f, -value);
            }
        }

        private IEnumerator<Routine> FadeOutKnivesLayerRoutine(int layer, float timeSeconds, CancellationToken cancellationToken) {
            var startAlpha = _knives[0].Images[layer].color.a;

            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                SetKnivesLayerAlpha(layer, Mathf.Lerp(startAlpha, 0f, Easing.OutSine(t)));
            });
        }

        private void SetKnivesLayerAlpha(int layer, float value) {
            for (int i = 0; i < _knives.Length; i++) {
                var image = _knives[i].Images[layer];

                image.color = image.color.But(a: value);
            }
        }
    }
}
