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
    }
}
