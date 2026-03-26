using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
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

        protected override void Awake() {
            base.Awake();

            if (_frontWaves.Length != _secondaryWaves.Length) {
                Debug.LogError("Front waves and secondary waves amount must be the same.");
            }
        }

        public override IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_chargeTimeSeconds, cancellationToken, (t) => {
                SetKnivesRadius(Mathf.Lerp(_startRadius, _chargeRadius, Easing.OutSine(t)));
                _knivesCanvasGroup.alpha = Easing.InSine(t);
            });

            AudioPlayer.PlayOneShot(_throwSound.Name);

            yield return Routine.DoOverTime(_moveToTargetTimeSeconds, cancellationToken, (t) => {
                SetKnivesRadius(Mathf.Lerp(_chargeRadius, _targetRadius, Easing.InSine(t)));
            });

            AudioPlayer.PlayOneShot(_hitSound.Name);

            _knivesCanvasGroup.alpha = 0f;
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

        private void SetKnivesRadius(float value) {
            var step = 360f / _knives.Length;

            for (int i = 0; i < _knives.Length; i++) {
                _knives[i].Move(Quaternion.Euler(0f, 0f, step * i) * new Vector2(0f, -value));
            }
        }
    }
}
