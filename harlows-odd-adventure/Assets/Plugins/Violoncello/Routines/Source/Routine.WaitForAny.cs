using System;
using System.Collections.Generic;

namespace Violoncello.Routines {
    public partial struct Routine {
        public static Routine WaitForAny(params IEnumerator<Routine>[] routines) {
            var awaiters = new RoutineAwaiter[routines.Length];

            for (int i = 0; i < awaiters.Length; i++) {
                awaiters[i] = Routine.Run(routines[i]);
            }

            return new Routine(WaitForAnyInternalRoutine(awaiters));
        }

        public static Routine WaitForAny(params RoutineAwaiter[] awaiters) {
            return new Routine(WaitForAnyInternalRoutine(awaiters));
        }

        public static Routine WaitForAny(IEnumerable<RoutineAwaiter> awaiters) {
            return new Routine(WaitForAnyInternalRoutine(awaiters));
        }

        private static IEnumerator<Routine> WaitForAnyInternalRoutine(IEnumerable<RoutineAwaiter> awaiters) {
            var awaitersList = new List<RoutineAwaiter>(awaiters);

            while (true) {
                foreach (var awaiter in awaitersList) {
                    if (awaiter.IsComplete) {
                        yield break;
                    }
                }

                yield return WaitForPlayerLoopTiming(PlayerLoopTiming.PreUpdate);
            }
        }
    }
}
