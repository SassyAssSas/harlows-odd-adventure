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
                if (!_value?.Equals(value) ?? value != null) {
                    _value = value;
                    ValueChanged?.Invoke(this, value);
                }
            }
        }

        public event Action<IReadOnlyObservable<T>, T> ValueChanged;

        public Observable() {
            
        }

        public Observable(T value) {
            _value = value;
        }

        public static implicit operator T(Observable<T> b) => b.Value;
    }
}
