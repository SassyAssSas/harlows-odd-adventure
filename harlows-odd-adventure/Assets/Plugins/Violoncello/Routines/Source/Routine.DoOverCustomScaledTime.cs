using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Violoncello.Routines {
    public partial struct Routine {
        public static Routine DoOverCustomScaledTime(float timeSeconds, CancellationToken cancellationToken, Func<float> timeScaleGetter, Action<float> action) {
            return new Routine(PlayerLoopTiming.Update, DoOverCustomScaledTimeRoutine(timeSeconds, cancellationToken, timeScaleGetter, action));
        }

        public static Routine DoOverCustomScaledTime(float timeSeconds, CancellationToken cancellationToken, Func<float> timeScaleGetter, Action<float, float> action) {
            return new Routine(PlayerLoopTiming.Update, DoOverCustomScaledTimeRoutine(timeSeconds, cancellationToken, timeScaleGetter, action));
        }

        public static Routine DoOverCustomScaledTime(float timeSeconds, PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken, Func<float> timeScaleGetter, Action<float> action) {
            return new Routine(playerLoopTiming, DoOverCustomScaledTimeRoutine(timeSeconds, cancellationToken, timeScaleGetter, action, playerLoopTiming));
        }

        public static Routine DoOverCustomScaledTime(float timeSeconds, PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken, Func<float> timeScaleGetter, Action<float, float> action) {
            return new Routine(playerLoopTiming, DoOverCustomScaledTimeRoutine(timeSeconds, cancellationToken, timeScaleGetter, action, playerLoopTiming));
        }

        private static IEnumerator<Routine> DoOverCustomScaledTimeRoutine(float timeSeconds, CancellationToken cancellationToken, Func<float> timeScaleGetter, Action<float> action,  PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update) {
            var t = 0f;

            while (t != 1f && !cancellationToken.IsCancellationRequested) {
                var scaledDeltaTime = Time.deltaTime * timeScaleGetter.Invoke();
                t = timeSeconds > 0f
                    ? Mathf.Clamp01(t + scaledDeltaTime / timeSeconds)
                    : 1f;

                action.Invoke(t);

                yield return WaitForPlayerLoopTiming(playerLoopTiming);
            }
        }

        private static IEnumerator<Routine> DoOverCustomScaledTimeRoutine(float timeSeconds, CancellationToken cancellationToken, Func<float> timeScaleGetter, Action<float, float> action, PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update) {
            var t = 0f;
            var elapsedTime = 0f;

            while (t != 1f && !cancellationToken.IsCancellationRequested) {
                var scaledDeltaTime = Time.deltaTime * timeScaleGetter.Invoke();
                t = timeSeconds > 0f
                    ? Mathf.Clamp01(t + scaledDeltaTime / timeSeconds)
                    : 1f;

                elapsedTime += scaledDeltaTime;

                action.Invoke(t, elapsedTime);

                yield return WaitForPlayerLoopTiming(playerLoopTiming);
            }
        }
    }
}
