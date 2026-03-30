using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(CanvasGroup))]
    public class RoomNameView : MonoBehaviour {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private TextMeshProUGUI _text;

        [SerializeField]
        private TextMeshProUGUI _shadow;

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
        
        public IEnumerator<Routine> ShowRoomRoutine(string name, CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            
            yield return Routine.WaitForSubroutine(ShowRoomInternalRoutine(name, cts.Token));
        }

        private IEnumerator<Routine> ShowRoomInternalRoutine(string name, CancellationToken cancellationToken) {
            _text.text = name;
            _shadow.text = name;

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
