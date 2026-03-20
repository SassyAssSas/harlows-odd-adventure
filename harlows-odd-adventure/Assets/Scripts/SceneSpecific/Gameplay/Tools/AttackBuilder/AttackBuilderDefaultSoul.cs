using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class AttackBuilderDefaultSoul : Soul {
        [Header("Boost Items Effects")]
        [SerializeField]
        private bool _canDash;

        [SerializeField]
        private bool _increaseGrazeArea;

        [SerializeField]
        private int _extraInvincibilityFrames;

        protected override bool GetCanDash() {
            return _canDash;
        }

        protected override int GetExtraInvincibilityFrames() {
            return _extraInvincibilityFrames;
        }

        protected override bool GetIncreaseGrazeArea() {
            return _increaseGrazeArea;
        }

        protected override bool TryPayForDash() {
            return true;
        }
    }
}
