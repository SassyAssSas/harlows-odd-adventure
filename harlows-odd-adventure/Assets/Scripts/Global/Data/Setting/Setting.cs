using System;
using UnityEngine;

namespace Violoncello.Bluename {
    public abstract class Setting : ScriptableObject {
        [field: SerializeField]
        public string Name { get; protected set; }

        [field: SerializeField, TextArea]
        public string Description { get; protected set; }

        public abstract void ToggleValue();
        public abstract string GetValueString();
    }

    public abstract class Setting<T> : Setting {
        private T _value;
        public T Value {
            get => _value;
            set {
                _value = value;
                OnValueChanged?.Invoke(value);
            }
        }
        public event Action<T> OnValueChanged;
    }
}
