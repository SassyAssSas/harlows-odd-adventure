using System;
using UnityEngine;

namespace Violoncello.Harlow {
    [Serializable]
    public class Observable<T> : IReadOnlyObservable<T> where T : IEquatable<T> {
        [SerializeField, Tooltip("Do not edit during runtime.")]
        private T _value;
        public T Value {
            get => _value;
            set {
                if (_setter != null) {
                    value = _setter.Invoke(value);
                }

                if (!_value?.Equals(value) ?? value != null) { // If values are the same (including if both are null), nothing will happen
                    _value = value;
                    ValueChanged?.Invoke(this, value);
                }
            }
        }

        private Func<T, T> _setter;

        public event Action<IReadOnlyObservable<T>, T> ValueChanged;

        public Observable(Func<T, T> setter = null) {
            _setter = setter;
        }

        public Observable(T value, Func<T, T> setter = null) {
            _value = value;
            _setter = setter;
        }

        public static implicit operator T(Observable<T> b) => b.Value;
    }
}
