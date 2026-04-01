using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Violoncello.Routines {
    public partial struct Routine {
        public static Routine WaitForSecondsOrCondition(float timeSeconds, Func<bool> condition, CancellationToken cancellationToken = default) {
            return new Routine(PlayerLoopTiming.Update, WaitForSecondsOrConditionRoutine(timeSeconds, condition, cancellationToken));
        }

        private static IEnumerator<Routine> WaitForSecondsOrConditionRoutine(float timeSeconds, Func<bool> condition, CancellationToken cancellationToken) {
            if (timeSeconds <= 0) {
                yield return NextFrame();
                yield break;
            }

            var elapsedTime = 0f;

            while (elapsedTime < timeSeconds && !condition.Invoke() && !cancellationToken.IsCancellationRequested) {
                elapsedTime += Time.deltaTime;
                
                yield return NextFrame();
            }
        }
    }
}
