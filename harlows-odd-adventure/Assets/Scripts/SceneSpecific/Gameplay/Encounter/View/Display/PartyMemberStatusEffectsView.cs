using System;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class PartyMemberStatusEffectsView : MonoBehaviour {
        [SerializeField]
        private Image[] _icons;

        private void Awake() {
            Clear();
        }

        private void OnValidate() {
            _icons ??= Array.Empty<Image>();
        }

        public void Clear() {
            foreach (var icon in _icons) {
                icon.color = icon.color.But(a: 0f);
            }
        }

        public void SetEffects(StatusEffectList statusEffects) {
            Clear();

            var length = Mathf.Min(statusEffects.Count, _icons.Length);

            for (int i = 0; i < length; i++) {
                var icon = _icons[i];
                var statusEffect = statusEffects[i];
                
                icon.color = icon.color.But(a: 1f);
                icon.sprite = statusEffect.Config.Icon;
            }
        }
    }
}
