namespace Violoncello.Bluename {
    public readonly struct DoubleIdICollectiontem<T> {
        public readonly int FixedId { get; }
        public readonly int OrderId { get; }
        public readonly T Item { get; }

        public DoubleIdICollectiontem(int fixedId, int orderId, T item) {
            FixedId = fixedId;
            OrderId = orderId;
            Item = item;
        }
    }
}
