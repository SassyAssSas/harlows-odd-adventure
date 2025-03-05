using System;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Routines {
    public readonly partial struct Routine {
        internal readonly PlayerLoopTiming Timing { get; }

        private readonly IEnumerator<Routine> _innerEnumerator;
        
        public Routine(IEnumerator<Routine> routineEnumerator) {
            Timing = PlayerLoopTiming.Initialization;
            _innerEnumerator = routineEnumerator;
        }

        private Routine(PlayerLoopTiming timing) {
            Timing = timing;
            _innerEnumerator = null;
        }

        private Routine(PlayerLoopTiming timing, IEnumerator<Routine> innerRoutine) {
            Timing = timing;
            _innerEnumerator = innerRoutine;
        }

        public static RoutineAwaiter Run(IEnumerator<Routine> routine, RoutinePriority priority = default, PauseToken pauseToken = default) {
            return RoutineRunner.Run(routine, priority, pauseToken);
        }

        public static RoutineAwaiter Run(Func<IEnumerator<Routine>> routineCallback, RoutinePriority priority = default, PauseToken pauseToken = default) => Run(routineCallback.Invoke(), priority, pauseToken);

        internal bool TryGetInternalRoutine(out IEnumerator<Routine> routine) {
            routine = _innerEnumerator;

            return routine != null;
        }
    }
}