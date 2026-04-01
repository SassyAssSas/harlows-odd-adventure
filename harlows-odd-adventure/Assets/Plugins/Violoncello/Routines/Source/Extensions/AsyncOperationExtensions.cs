using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Routines {
    public static class AsyncOperationExtensions {
        public static RoutineAwaiter ToRoutine(this AsyncOperation asyncOperation) {
            return Routine.Run(WaitForAsyncOperationRoutine(asyncOperation));
        }

        private static IEnumerator<Routine> WaitForAsyncOperationRoutine(AsyncOperation asyncOperation) {
            while (!asyncOperation.isDone) {
                yield return Routine.NextFrame();
            }
        }
    }
}
