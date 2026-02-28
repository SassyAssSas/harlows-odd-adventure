using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Violoncello.Routines {
    public partial struct Routine {
        public static Routine DoOverTime(float timeSeconds, CancellationToken cancellationToken, Action<float> action) {
            return new Routine(PlayerLoopTiming.Update, DoOverTimeRoutine(timeSeconds, cancellationToken, action));
        }

        public static Routine DoOverTime(float timeSeconds, CancellationToken cancellationToken, Action<float, float> action) {
            return new Routine(PlayerLoopTiming.Update, DoOverTimeRoutine(timeSeconds, cancellationToken, action));
        }

        public static Routine DoOverTime(float timeSeconds, PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken, Action<float> action) {
            return new Routine(playerLoopTiming, DoOverTimeRoutine(timeSeconds, cancellationToken, action, playerLoopTiming));
        }

        public static Routine DoOverTime(float timeSeconds, PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken, Action<float, float> action) {
            return new Routine(playerLoopTiming, DoOverTimeRoutine(timeSeconds, cancellationToken, action, playerLoopTiming));
        }

        private static IEnumerator<Routine> DoOverTimeRoutine(float timeSeconds, CancellationToken cancellationToken, Action<float> action, PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update) {
            var t = 0f;

            while (t != 1f && !cancellationToken.IsCancellationRequested) {
                t = timeSeconds > 0f
                    ? Mathf.Clamp01(t + Time.deltaTime / timeSeconds)
                    : 1f;

                action?.Invoke(t);

                yield return WaitForPlayerLoopTiming(playerLoopTiming);
            }
        }

        private static IEnumerator<Routine> DoOverTimeRoutine(float timeSeconds, CancellationToken cancellationToken, Action<float, float> action, PlayerLoopTiming playerLoopTiming = PlayerLoopTiming.Update) {
            var t = 0f;
            var elapsedTime = 0f;

            while (t != 1f && !cancellationToken.IsCancellationRequested) {
                t = timeSeconds > 0f
                    ? Mathf.Clamp01(t + Time.deltaTime / timeSeconds)
                    : 1f;

                elapsedTime += Time.deltaTime;

                action?.Invoke(t, elapsedTime);

                yield return WaitForPlayerLoopTiming(playerLoopTiming);
            }
        }
    }
}
