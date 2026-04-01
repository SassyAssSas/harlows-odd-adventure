using System;
using System.Collections.Generic;
using System.Threading;

namespace Violoncello.Routines {
    public readonly partial struct Routine {
        public static Routine WaitUntil(Func<bool> predicate, CancellationToken cancellationToken = default) {
            return new Routine(PlayerLoopTiming.PreUpdate, WaitUntilRoutine(predicate, PlayerLoopTiming.PreUpdate, cancellationToken));
        }

        public static Routine WaitUntil(Func<bool> predicate, PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken = default) {
            return new Routine(PlayerLoopTiming.PreUpdate, WaitUntilRoutine(predicate, playerLoopTiming, cancellationToken));
        }

        private static IEnumerator<Routine> WaitUntilRoutine(Func<bool> predicate, PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken = default) {
            while (!cancellationToken.IsCancellationRequested && !predicate.Invoke()) {
                yield return WaitForPlayerLoopTiming(playerLoopTiming);
            }
        }
    }
}