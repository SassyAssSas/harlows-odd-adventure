using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Violoncello.Routines {
    public readonly partial struct Routine {
        public static Routine WaitForAsyncOperation(AsyncOperation asyncOperation, CancellationToken cancellationToken = default) {
            return new Routine(WaitForAsyncOperationRoutine(asyncOperation, cancellationToken));
        }

        private static IEnumerator<Routine> WaitForAsyncOperationRoutine(AsyncOperation asyncOperation, CancellationToken cancellationToken = default) {
            while (!cancellationToken.IsCancellationRequested && !asyncOperation.isDone) {
                yield return WaitForPlayerLoopTiming(PlayerLoopTiming.PreUpdate);
            }
        }
    }
}
