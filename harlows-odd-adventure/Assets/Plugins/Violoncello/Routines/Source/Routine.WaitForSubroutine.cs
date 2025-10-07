using System;
using System.Collections.Generic;

namespace Violoncello.Routines {
    public partial struct Routine {
        public static Routine WaitForSubroutine(IEnumerator<Routine> routine) {
            return new Routine(routine);
        }

        public static Routine WaitForSubroutine(Func<IEnumerator<Routine>> routine) {
            return new Routine(routine.Invoke());
        }

        public static Routine WaitForAll(params IEnumerator<Routine>[] routines) {
            var awaiters = new RoutineAwaiter[routines.Length];

            for (int i = 0; i < awaiters.Length; i++) {
                awaiters[i] = Routine.Run(routines[i]);
            }

            return new Routine(WaitForSubroutinesRoutine(awaiters));
        }

        public static Routine WaitForAll(params Func<IEnumerator<Routine>>[] routines) {
            var awaiters = new RoutineAwaiter[routines.Length];

            for (int i = 0; i < awaiters.Length; i++) {
                awaiters[i] = Routine.Run(routines[i]);
            }

            return new Routine(WaitForSubroutinesRoutine(awaiters));
        }

        public static Routine WaitForAll(params RoutineAwaiter[] awaiters) {
            return new Routine(WaitForSubroutinesRoutine(awaiters));
        }

        public static Routine WaitForAll(IEnumerable<RoutineAwaiter> awaiters) {
            return new Routine(WaitForSubroutinesRoutine(awaiters));
        }

        private static IEnumerator<Routine> WaitForSubroutinesRoutine(params RoutineAwaiter[] awaiters) {
            var awaitersList = new List<RoutineAwaiter>(awaiters);

            while (awaitersList.Count != 0) {
                awaitersList.RemoveAll(r => r.IsComplete);

                yield return WaitForPlayerLoopTiming(PlayerLoopTiming.PreUpdate);
            }
        }

        private static IEnumerator<Routine> WaitForSubroutinesRoutine(IEnumerable<RoutineAwaiter> awaiters) {
            var awaitersList = new List<RoutineAwaiter>(awaiters);

            while (awaitersList.Count != 0) {
                awaitersList.RemoveAll(r => r.IsComplete);

                yield return WaitForPlayerLoopTiming(PlayerLoopTiming.PreUpdate);
            }
        }
    }
}
