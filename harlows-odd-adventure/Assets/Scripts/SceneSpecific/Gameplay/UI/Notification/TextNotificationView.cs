using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class TextNotificationView : MonoBehaviour {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private TextMeshProUGUI _text;

        [SerializeField]
        private TextMeshProUGUI _shadow;

        [Header("Timings")]
        [SerializeField]
        private float _fadeInTimeSeconds;

        [SerializeField]
        private float _stayTimeSeconds;

        [SerializeField]
        private float _fadeOutTimeSeconds;

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        public IEnumerator<Routine> ShowRoutine(string text, CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(ShowInternalRoutine(text, cts.Token));
        }

        private IEnumerator<Routine> ShowInternalRoutine(string text, CancellationToken cancellationToken) {
            var regex = new Regex(@"<.*?>");
            
            _text.text = text;
            _shadow.text = regex.Replace(text, string.Empty);

            yield return Routine.WaitForSubroutine(FadeInRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(_stayTimeSeconds);

            yield return Routine.WaitForSubroutine(FadeOutRoutine(cancellationToken));
        }

        private IEnumerator<Routine> FadeInRoutine(CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_fadeInTimeSeconds, cancellationToken, (t) => {
                _canvasGroup.alpha = Easing.InSine(t);
            });
        }

        private IEnumerator<Routine> FadeOutRoutine(CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_fadeOutTimeSeconds, cancellationToken, (t) => {
                _canvasGroup.alpha = Easing.OutSine(1f - t);
            });
        }
    }
}
