using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Violoncello.Harlow.Gameplay {
    public class StatusEffectList : IEnumerable<StatusEffect> {
        private readonly List<StatusEffect> _backingList = new();

        public StatusEffect this[int index] {
            get => _backingList[index];
        }

        public int Count => _backingList.Count;

        public void Add(StatusEffectConfig statusEffectConfig) {
            var match = _backingList.FirstOrDefault(e => e.Config == statusEffectConfig);
            var turns = UnityEngine.Random.Range(statusEffectConfig.MinLastsTurns, statusEffectConfig.MaxLastsTurns + 1);

            if (match != null) {
                match.TurnsLeft += turns;
            }
            else {
                _backingList.Add(new(statusEffectConfig, turns));
            }
        }

        public void Add(StatusEffectConfig statusEffectConfig, int turns) {
            var match = _backingList.FirstOrDefault(e => e.Config == statusEffectConfig);

            if (match != null) {
                match.TurnsLeft += turns;
            }
            else {
                _backingList.Add(new(statusEffectConfig, turns));
            }
        }

        public void Remove(Effect effect) {
            _backingList.RemoveAll(e => e.Config.Effects.HasFlag(effect));
        }

        public void Remove(StatusEffectConfig statusEffectConfig) {
            _backingList.RemoveAll(e => e.Config == statusEffectConfig);
        }

        public void Remove(params StatusEffectConfig[] statusEffectConfigs) {
            if (statusEffectConfigs == null || statusEffectConfigs.Length == 0) {
                return;
            }

            _backingList.RemoveAll(e => statusEffectConfigs.Contains(e.Config));
        }

        public void ClearExcept(Effect effect) {
            _backingList.RemoveAll(e => !e.Config.Effects.HasFlag(effect));
        }

        public void Clear() {
            _backingList.Clear();
        }

        public void ClearPositive() {
            _backingList.RemoveAll(s => s.Config.Type == EffectType.Positive);
        }

        public void ClearNegative() {
            _backingList.RemoveAll(s => s.Config.Type == EffectType.Negative);
        }

        public void SkipTurn() {
            var toRemove = new List<StatusEffectConfig>();

            for (int i = 0; i < _backingList.Count; i++) {
                var effect = _backingList[i];

                effect.TurnsLeft--;

                if (effect.TurnsLeft <= 0) {
                    toRemove.Add(effect.Config);
                }
            }

            Remove(toRemove.ToArray());
        }

        public bool HasEffect(Effect effect) {
            return _backingList.Any(s => s.Config.Effects.HasFlag(effect));
        }

        public IEnumerator<StatusEffect> GetEnumerator() {
            return _backingList.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return _backingList.GetEnumerator();
        }
    }
}
