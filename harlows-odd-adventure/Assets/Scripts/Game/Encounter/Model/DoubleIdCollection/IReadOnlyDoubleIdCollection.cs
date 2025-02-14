using System.Collections.Generic;

namespace Violoncello.Bluename {
    public interface IReadOnlyDoubleIdCollection<T> : IEnumerable<DoubleIdICollectiontem<T>> {
        public T GetAtOrderId(int orderId);
        public T GetAtFixedId(int fixedId);
        public bool ContainsFixedId(int fixedId);
    }
}
