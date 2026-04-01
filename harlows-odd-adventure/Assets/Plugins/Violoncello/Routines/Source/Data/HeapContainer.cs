namespace Violoncello.Routines {
    public class HeapContainer<T> {
        public T Value { get; set; }

        public HeapContainer() {
            Value = default;
        }

        public HeapContainer(T value) {
            Value = value;
        }

        public static implicit operator T(HeapContainer<T> b) => b.Value;

        public override string ToString() {
            return Value.ToString();
        }
    }
}
