using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class GayLightsSkillView : SkillViewStrategy {
        [SerializeField]
        private Image _rainbow;

        [SerializeField]
        private float _rainbowRotationSpeed;

        [Header("Animation Time")]
        [SerializeField, Min(0f)]
        private float _spawnTimeSeconds;

        [SerializeField, Min(0f)]
        private float _intermediateTimeSeconds;

        [SerializeField, Min(0f)]
        private float _despawnTimeSeconds;

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public override IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            
            yield return Routine.DoOverTime(_spawnTimeSeconds / 2f, cancellationToken, (t) => {
                RotateRainbow();
                RectTransform.sizeDelta = Vector2.Lerp(new Vector2(0, 140), new Vector2(200, 100), Easing.InSine(t));
            });
            
            yield return Routine.DoOverTime(_spawnTimeSeconds / 2f, cancellationToken, (t) => {
                RotateRainbow();
                RectTransform.sizeDelta = Vector2.Lerp(new Vector2(200, 100), new Vector2(152, 140), Easing.InOutSine(t));
            });

            yield return Routine.DoOverTime(_intermediateTimeSeconds, cancellationToken, (t) => {
                RotateRainbow();
            });

            yield return Routine.DoOverTime(_despawnTimeSeconds, cancellationToken, (t) => {
                RotateRainbow();
                RectTransform.sizeDelta = Vector2.Lerp(new Vector2(152, 140), new Vector2(0, 160), Easing.InSine(t));
            });
        }

        private void RotateRainbow() {
            var rotation = _rainbow.rectTransform.eulerAngles.z + Time.deltaTime * _rainbowRotationSpeed;
            _rainbow.rectTransform.eulerAngles = _rainbow.rectTransform.eulerAngles.But(z: rotation);
        }
    }
}
