using System.Collections.Generic;

namespace Violoncello.Harlow {
    public interface IReadOnlyDoubleIdCollection<T> : IEnumerable<DoubleIdICollectionItem<T>> {
        public int Count { get; }

        public T GetAtOrderId(int orderId);
        public T GetAtFixedId(int fixedId);
        public bool ContainsFixedId(int fixedId);
    }
}
