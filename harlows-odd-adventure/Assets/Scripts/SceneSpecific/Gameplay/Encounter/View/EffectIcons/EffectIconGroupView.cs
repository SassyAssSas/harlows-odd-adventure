using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform))]
    public class EffectIconGroupView : MonoBehaviour {
        [SerializeField]
        private EffectIconView[] _iconViews = new EffectIconView[5];

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private readonly List<StatusEffectConfig> _effects = new();

        private void OnValidate() {
            _iconViews ??= new EffectIconView[5];

            if (_iconViews.Length != 5) {
                Array.Resize(ref _iconViews, 5);
            }
        }

        public void Reinitialize(StatusEffectList list) {
            if (list.Count > 5) {
                Debug.LogError("Can't display more than 5 status effects at once.");
                return;
            }

            _effects.Clear();
            _effects.AddRange(list.Select(c => c.Config));

            UpdateIcons();
        }

        public void Add(StatusEffectConfig statusEffect) {
            if (_effects.Contains(statusEffect)) {
                return;
            }

            if (_effects.Count == 5) {
                Debug.LogError("Can't display more than 5 status effects at once.");
                return;
            }

            _effects.Add(statusEffect);

            UpdateIcons();
        }

        public void Remove(Effect effectType) {
            _effects.RemoveAll(e => e.Effects == effectType);

            UpdateIcons();
        }

        public void Clear() {
            _effects.Clear();

            UpdateIcons();
        }

        private void UpdateIcons() {
            for (int i = 0; i < _iconViews.Length; i++) {
                var view = _iconViews[i];

                if (i < _effects.Count) {
                    view.Sprite = _effects[i].Icon;
                    view.gameObject.SetActive(true);
                }
                else {
                    view.gameObject.SetActive(false);
                }
            }
        }

        public class Pool : MonoMemoryPool<Vector2, EffectIconGroupView> {
            protected override void Reinitialize(Vector2 position, EffectIconGroupView view) {
                view.RectTransform.anchoredPosition = position;
            }

            protected override void OnDespawned(EffectIconGroupView view) {
                view.Clear();
            }
        }
    }
}
