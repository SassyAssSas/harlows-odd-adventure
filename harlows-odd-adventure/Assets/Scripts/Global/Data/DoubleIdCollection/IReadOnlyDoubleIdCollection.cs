using System.Collections.Generic;

namespace Violoncello.Harlow {
    public interface IReadOnlyDoubleIdCollection<T> : IEnumerable<DoubleIdCollectionItem<T>> {
        public int Count { get; }

        public T GetAtOrderId(int orderId);
        public T GetAtFixedId(int fixedId);
        public bool TryGetAtFixedId(int fixedId, out T value);
        public bool ContainsFixedId(int fixedId);
    }
}
