namespace Violoncello.Bluename {
    public readonly struct DoubleIdICollectionItem<T> {
        public readonly int FixedId { get; }
        public readonly int OrderId { get; }
        public readonly T Item { get; }

        public DoubleIdICollectionItem(int fixedId, int orderId, T item) {
            FixedId = fixedId;
            OrderId = orderId;
            Item = item;
        }
    }
}
