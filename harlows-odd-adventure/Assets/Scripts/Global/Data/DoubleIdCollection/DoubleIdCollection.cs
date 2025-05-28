using System.Collections;
using System.Collections.Generic;
using static Codice.Client.BaseCommands.QueryParser;

namespace Violoncello.Harlow {
    public class DoubleIdCollection<T> : IReadOnlyDoubleIdCollection<T>, IEnumerable<DoubleIdICollectionItem<T>> {
        public int Count => _itemsList.Count;

        private Dictionary<int, T> _dictionary;
        private List<int> _fixedIdsList;
        private List<T> _itemsList;

        public DoubleIdCollection() {
            _dictionary = new();
            _itemsList = new();
            _fixedIdsList = new();
        }

        public DoubleIdCollection(IEnumerable<DoubleIdICollectionItem<T>> enumerable) {
            _dictionary = new();
            _itemsList = new();
            _fixedIdsList = new();

            foreach (var element in enumerable) {
                _dictionary.Add(element.FixedId, element.Item);
                _itemsList.Add(element.Item);
                _fixedIdsList.Add(element.FixedId);
            }
        }

        public void Clear() {
            _dictionary.Clear();
            _itemsList.Clear();
            _fixedIdsList.Clear();
        }

        public void Add(int fixedId, T value) {
            _dictionary.Add(fixedId, value);
            _itemsList.Add(value);
            _fixedIdsList.Add(fixedId);
        }

        public void RemoveAtFixedId(int fixedId) {
            var value = _dictionary[fixedId];

            _dictionary.Remove(fixedId);
            _itemsList.Remove(value);
            _fixedIdsList.Remove(fixedId);
        }

        public void RemoveAtOrderId(int orderId) {
            var fixedId = _fixedIdsList[orderId];

            _dictionary.Remove(fixedId);
            _itemsList.RemoveAt(orderId);
            _fixedIdsList.RemoveAt(orderId);
        }

        public bool ContainsFixedId(int fixedId) {
            return _dictionary.ContainsKey(fixedId);
        }

        public T GetAtOrderId(int orderId) {
            return _itemsList[orderId];
        }

        public DoubleIdICollectionItem<T> GetAtOrderIdWithMeta(int orderId) {
            var item = _itemsList[orderId];
            var fixedId = _fixedIdsList[orderId];

            return new(fixedId, orderId, item);
        }

        public void SetAtOrderId(int orderId, T value) {
            _itemsList[orderId] = value;
        }

        public T GetAtFixedId(int fixedId) {
            return _dictionary[fixedId];
        }

        public void SetAtFixedId(int fixedId, T value) {
            if (!_dictionary.ContainsKey(fixedId)) {
                throw new KeyNotFoundException(fixedId.ToString());
            }

            _dictionary[fixedId] = value;
        }
        
        public IEnumerator<DoubleIdICollectionItem<T>> GetEnumerator() {
            for (int orderId = 0; orderId < Count; orderId++) {
                var item = _itemsList[orderId];
                var fixedId = _fixedIdsList[orderId];

                yield return new(fixedId, orderId, item);
            }
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return GetEnumerator();
        }
    }
}
