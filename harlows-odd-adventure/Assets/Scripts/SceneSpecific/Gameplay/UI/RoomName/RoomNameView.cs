using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(CanvasGroup))]
    public class RoomNameView : MonoBehaviour {
        [SerializeField]
        private float _fadeInTimeSeconds;

        [SerializeField]
        private float _stayTimeSeconds;

        [SerializeField]
        private float _fadeOutTimeSeconds;

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private TextMeshProUGUI[] _textMeshProBuffers;
        private TextMeshProUGUI[] TextMeshPros => this.GetComponentsInChildrenBuffer(ref _textMeshProBuffers);

        private CancellationTokenSource cts;

        public IEnumerator<Routine> ShowRoomRoutine(string name, CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(ShowRoomInternalRoutine(name, cts.Token));
        }

        private IEnumerator<Routine> ShowRoomInternalRoutine(string name, CancellationToken cancellationToken) {
            foreach (var item in TextMeshPros) {
                item.text = name;
            }

            yield return Routine.WaitForSubroutine(FadeInRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(_stayTimeSeconds);

            yield return Routine.WaitForSubroutine(FadeOutRoutine(cancellationToken));
        }

        private IEnumerator<Routine> FadeInRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _fadeInTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _fadeInTimeSeconds)
                    : 1f;

                CanvasGroup.alpha = elapsedTime;

                yield return Routine.NextFrame();
            }   
        }

        private IEnumerator<Routine> FadeOutRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _fadeOutTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _fadeOutTimeSeconds)
                    : 1f;

                CanvasGroup.alpha = 1f - elapsedTime;

                yield return Routine.NextFrame();
            }
        }
    }
}
