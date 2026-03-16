using System.Collections.Generic;
using System.Threading;
namespace Violoncello.Routines {
    public partial struct Routine {
        public static Routine Never(CancellationToken cancellationToken, PlayerLoopTiming timing = PlayerLoopTiming.Update) {
            return new Routine(timing, NeverRoutine(cancellationToken));
        }

        private static IEnumerator<Routine> NeverRoutine(CancellationToken cancellationToken, PlayerLoopTiming timing = PlayerLoopTiming.Update) {
            while (!cancellationToken.IsCancellationRequested) {
                yield return WaitForPlayerLoopTiming(timing);
            }
        }
    }
}
