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

        public void Add(StatusEffectConfig statusEffectConfig, int turns) {
            var match = _backingList.FirstOrDefault(e => e.Config == statusEffectConfig);

            if (match != null) {
                match.TurnsLeft += turns;
            }
            else {
                _backingList.Add(new(statusEffectConfig, turns));
            }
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

        public void Clear() {
            _backingList.Clear();
        }

        public void SkipTurn() {
            var toRemove = new List<StatusEffectConfig>();

            for (int i = 0; i < _backingList.Count; i++) {
                var effect = _backingList[i];

                effect.TurnsLeft--;

                if (effect.TurnsLeft < 1) {
                    toRemove.Add(effect.Config);
                }
            }

            Remove(toRemove.ToArray());
        }

        public IEnumerator<StatusEffect> GetEnumerator() {
            return _backingList.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() {
            return _backingList.GetEnumerator();
        }
    }
}
