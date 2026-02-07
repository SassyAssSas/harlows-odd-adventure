using System;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [Serializable]
    public class WeightsFairnessSystem {
        private float[] _weights;
        public IReadOnlyList<float> Weights => _weights;

        private float _cost;
        public float Cost { get => _cost; set => _cost = Mathf.Clamp01(value); }

        public WeightsFairnessSystem(int amount, float cost) {
            _weights = new float[amount];
            Array.Fill(_weights, 1f / amount);

            _cost = cost;
        }

        public int GetRandomIdAndRecalculateWeights() {
            var id = SelectId();

            RecalculateWeights(id);

            return id;
        }

        private int SelectId() {
            var value = UnityEngine.Random.value;
            var sum = 0f;

            for (int i = 0; i < _weights.Length; i++) {
                if (_weights[i] == 0f) {
                    continue;
                }

                sum += _weights[i];

                if (value <= sum) {
                    return i;
                }
            }

            return 0;
        }

        private void RecalculateWeights(int selectedId) {
            var cost = _weights[selectedId] < Cost
                ? _weights[selectedId]
                : Cost;

            _weights[selectedId] -= cost;

            var part = cost / (_weights.Length - 1);

            for (int i = 0; i < _weights.Length; i++) {
                if (i != selectedId) {
                    _weights[i] += part;
                }
            }
        }

        public override string ToString() {
            return $"({string.Join("; ", _weights)})";
        }
    }
}
