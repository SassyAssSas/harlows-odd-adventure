using System;

namespace Violoncello.Harlow {
    public class Observable<T> {
        private T _value;
        public T Value {
            get => _value;
            set {
                _value = value;

                OnValueChanged?.Invoke(this, value);
            }
        }

        public event Action<Observable<T>, T> OnValueChanged;

        public static implicit operator T(Observable<T> b) => b.Value;
    }
}
