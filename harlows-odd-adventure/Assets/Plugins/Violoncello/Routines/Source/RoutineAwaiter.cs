using System;

namespace Violoncello.Routines {
    public class RoutineAwaiter {
        public bool IsComplete { get; private set; }

        private Action _onCompleteCallback;

        internal void Complete() {
            IsComplete = true;

            _onCompleteCallback?.Invoke();
        }

        public void Then(Action callback) {
            _onCompleteCallback = callback;
        }
    }

    public class RoutineAwaiter<T> {
        private Action<T> _onCompleteCallback;

        internal void Complete(T result) {
            _onCompleteCallback?.Invoke(result);
        }

        public void Then(Action<T> callback) {
            _onCompleteCallback = callback;
        }
    }
}
