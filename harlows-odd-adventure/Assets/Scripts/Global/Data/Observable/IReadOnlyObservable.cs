using System;

namespace Violoncello.Harlow {
    public interface IReadOnlyObservable<T> where T : IEquatable<T> {
        public T Value { get; }
        public event Action<IReadOnlyObservable<T>, T> ValueChanged;
    }
}
