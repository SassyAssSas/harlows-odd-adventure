namespace Violoncello.Harlow {
    public interface IReadOnlyItemAmountPair<T> {
        public T Item { get; }
        public int Amount { get; }
    }
}
