using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Violoncello.Routines {
    public partial struct Routine {
        public static Routine DoOverTime(float timeSeconds, CancellationToken cancellationToken, Action<float> action) {
            return new Routine(PlayerLoopTiming.Update, DoOverTimeRoutine(timeSeconds, cancellationToken, action));
        }

        private static IEnumerator<Routine> DoOverTimeRoutine(float timeSeconds, CancellationToken cancellationToken, Action<float> action) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                action?.Invoke(elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
