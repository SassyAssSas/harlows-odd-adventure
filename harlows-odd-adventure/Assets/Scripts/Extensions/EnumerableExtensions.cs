using System.Collections.Generic;

namespace Violoncello.Harlow {
    public static class EnumerableExtensions {
        public static DoubleIdCollection<T> ToDoubleIdCollection<T>(this IEnumerable<DoubleIdICollectionItem<T>> enumerable) {
            return new DoubleIdCollection<T>(enumerable);
        }
    }
}
