namespace Violoncello.Bluename {
    public interface IReadOnlyItemAmountPair<T> {
        public T Item { get; }
        public int Amount { get; }
    }
}
