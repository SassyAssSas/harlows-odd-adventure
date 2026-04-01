using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [Serializable]
    public class ItemList<T> : IEnumerable<ItemAmountPair<T>> where T : Item {
        [SerializeField]
        private List<ItemAmountPair<T>> _backingList;

        public int Count => _backingList.Count;

        public IReadOnlyItemAmountPair<T> this[int id] {
            get => _backingList[id];
        }

        public ItemList() {
            _backingList ??= new();
        }

        public ItemList(int capacity) {
            _backingList = new(capacity);
        }

        public ItemList(IEnumerable<ItemAmountPair<T>> collection) {
            _backingList = new(collection);
        }

        public ItemList<T> Clone() {
            var collection = _backingList.Select(p => new ItemAmountPair<T>(p));

            return new(collection);
        }

        public void Add(T item, int amount) {
            var pair = _backingList.FirstOrDefault(p => p.Item == item);

            if (pair != null) {
                pair.Amount += amount;
            }
            else {
                _backingList.Add(new(item, amount));
            }
        }

        public void Remove(T item, int amount) {
            var pair = _backingList.FirstOrDefault(p => p.Item == item);

            if (pair != null) {
                pair.Amount = Math.Max(pair.Amount - amount, 0);

                if (pair.Amount == 0) {
                    _backingList.Remove(pair);
                }
            }
        }

        public void Remove(T item) {
            var pair = _backingList.FirstOrDefault(p => p.Item == item);

            if (pair != null) {
                _backingList.Remove(pair);
            }
        }

        public void RemoveAt(int index, int amount) {
            var pair = _backingList[index];
            
            pair.Amount = Math.Max(pair.Amount - amount, 0);

            if (pair.Amount == 0) {
                _backingList.Remove(pair);
            }
        }

        public void RemoveWhere(Predicate<ItemAmountPair<T>> predicate) {
            _backingList.RemoveAll(predicate);
        }

        public void Clear() {
            _backingList.Clear();
        }

        public int GetAmountOf(T item) {
            var pair = _backingList.FirstOrDefault(p => p.Item == item);

            if (pair != null) {
                return pair.Amount;
            }
            else {
                return 0;
            }
        }

        public IEnumerator<ItemAmountPair<T>> GetEnumerator() {
            return _backingList.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return _backingList.GetEnumerator();
        }
    }
}
